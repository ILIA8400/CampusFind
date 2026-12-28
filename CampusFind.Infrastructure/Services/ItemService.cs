using CampusFind.Infrastructure.Data;
using CampusFind.Core.Entities;
using CampusFind.Core.Enums;
using CampusFind.Core.Interfaces;
using CampusFind.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace CampusFind.Infrastructure.Services;

/// <summary>Lost and found item business logic.</summary>
public class ItemService : IItemService
{
    private readonly ApplicationDbContext _db;
    private readonly INotificationService _notifications;
    private readonly IImageStorageService _imageStorage;

    public ItemService(ApplicationDbContext db, INotificationService notifications, IImageStorageService imageStorage)
    {
        _db = db;
        _notifications = notifications;
        _imageStorage = imageStorage;
    }

    private static string UiStatusLabel(ItemStatus status) => status switch
    {
        ItemStatus.Pending => "در انتظار تأیید",
        ItemStatus.Published => "منتشرشده",
        ItemStatus.Rejected => "ردشده",
        ItemStatus.Claimed => "مطالبه‌شده",
        ItemStatus.Returned => "بازگردانده‌شده",
        ItemStatus.Closed => "بسته‌شده",
        _ => status.ToString()
    };

    private static string UiTypeLabel(ItemType type) => type == ItemType.Lost ? "گمشده" : "یافته‌شده";

    public async Task<PagedResult<LostFoundItem>> SearchPublishedAsync(ItemSearchQuery query)
    {
        var page = Math.Max(query.Page, 1);
        var pageSize = Math.Clamp(query.PageSize, 1, 48);

        var items = BuildPublicQuery(query);
        var totalCount = await items.CountAsync();
        var results = await ApplySort(items, query.SortBy)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResult<LostFoundItem>(results, page, pageSize, totalCount);
    }

    public async Task<PagedResult<LostFoundItem>> AdminSearchAsync(AdminItemSearchQuery query)
    {
        var page = Math.Max(query.Page, 1);
        var pageSize = Math.Clamp(query.PageSize, 1, 50);

        var items = _db.Items
            .AsNoTracking()
            .Include(i => i.Category)
            .Include(i => i.User)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim();
            items = items.Where(i => i.Title.Contains(term) || i.Location.Contains(term));
        }

        if (query.Type is ItemType type)
        {
            items = items.Where(i => i.Type == type);
        }

        if (query.Status is ItemStatus status)
        {
            items = items.Where(i => i.Status == status);
        }

        if (query.CategoryId is int categoryId)
        {
            items = items.Where(i => i.CategoryId == categoryId);
        }

        var totalCount = await items.CountAsync();
        var results = await items
            .OrderByDescending(i => i.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResult<LostFoundItem>(results, page, pageSize, totalCount);
    }

    public async Task<PagedResult<LostFoundItem>> GetUserReportsAsync(string userId, int page, int pageSize = 10)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 50);

        var query = _db.Items
            .AsNoTracking()
            .Include(i => i.Category)
            .Where(i => i.UserId == userId);

        var totalCount = await query.CountAsync();
        var results = await query
            .OrderByDescending(i => i.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResult<LostFoundItem>(results, page, pageSize, totalCount);
    }

    public async Task<IReadOnlyList<LostFoundItem>> GetRecentPublishedAsync(int count)
    {
        return await _db.Items
            .AsNoTracking()
            .Include(i => i.Category)
            .Include(i => i.User)
            .Where(i => i.Status == ItemStatus.Published)
            .OrderByDescending(i => i.CreatedAt)
            .Take(count)
            .ToListAsync();
    }

    public Task<LostFoundItem?> GetPublicItemAsync(int id)
    {
        return _db.Items
            .AsNoTracking()
            .Include(i => i.Category)
            .Include(i => i.User)
            .FirstOrDefaultAsync(i => i.Id == id
                && (i.Status == ItemStatus.Published || i.Status == ItemStatus.Claimed || i.Status == ItemStatus.Returned));
    }

    public Task<LostFoundItem?> GetItemAsync(int id)
    {
        return _db.Items
            .AsNoTracking()
            .Include(i => i.Category)
            .Include(i => i.User)
            .FirstOrDefaultAsync(i => i.Id == id);
    }

    public async Task<ServiceResult> CreateAsync(LostFoundItem item)
    {
        item.Title = item.Title.Trim();
        item.Description = item.Description.Trim();
        item.Location = item.Location.Trim();
        item.CreatedAt = DateTime.UtcNow;
        item.UpdatedAt = null;
        // New reports are always moderated before publication.
        item.Status = ItemStatus.Pending;

        _db.Items.Add(item);
        await _db.SaveChangesAsync();

        await _notifications.NotifyAsync(
            item.UserId,
            "گزارش شما ثبت شد",
            $"گزارش {UiTypeLabel(item.Type)} «{item.Title}» با موفقیت ثبت شد و پس از تأیید مدیر به‌صورت عمومی نمایش داده می‌شود.",
            relatedItemId: item.Id);

        return ServiceResult.Ok();
    }

    public async Task<ServiceResult> UpdateAsync(LostFoundItem item, string userId, bool isAdmin)
    {
        var existing = await _db.Items
            .Include(i => i.Category)
            .FirstOrDefaultAsync(i => i.Id == item.Id);

        if (existing is null)
        {
            return ServiceResult.Fail("گزارش پیدا نشد؛ ممکن است حذف شده باشد.");
        }

        if (!ItemRules.CanUserModify(existing, userId, isAdmin))
        {
            return ServiceResult.Fail("شما فقط می‌توانید گزارش‌های خودتان را در حالت «در انتظار تأیید» یا «ردشده» ویرایش کنید.");
        }

        existing.Title = item.Title.Trim();
        existing.Description = item.Description.Trim();
        existing.CategoryId = item.CategoryId;
        existing.Type = item.Type;
        existing.Location = item.Location.Trim();
        existing.EventDate = item.EventDate;
        existing.UpdatedAt = DateTime.UtcNow;

        // The caller controls the resulting image:
        // - a new path means "use the newly uploaded image",
        // - the same path means "keep the current image",
        // - null means "remove the current image".
        var oldImage = existing.ImagePath;
        existing.ImagePath = item.ImagePath;
        await _db.SaveChangesAsync();

        if (oldImage is not null && !string.Equals(oldImage, existing.ImagePath, StringComparison.OrdinalIgnoreCase))
        {
            _imageStorage.DeleteImage(oldImage);
        }

        return ServiceResult.Ok();
    }

    public async Task<ServiceResult> DeleteAsync(int id, string userId, bool isAdmin)
    {
        var item = await _db.Items
            .Include(i => i.Claims)
            .FirstOrDefaultAsync(i => i.Id == id);

        if (item is null)
        {
            return ServiceResult.Fail("گزارش پیدا نشد؛ ممکن است قبلاً حذف شده باشد.");
        }

        if (!ItemRules.CanUserModify(item, userId, isAdmin))
        {
            return ServiceResult.Fail("شما فقط می‌توانید گزارش‌های خودتان را در حالت «در انتظار تأیید» یا «ردشده» حذف کنید.");
        }

        _db.Items.Remove(item);
        await _db.SaveChangesAsync();
        _imageStorage.DeleteImage(item.ImagePath);
        return ServiceResult.Ok();
    }

    public async Task<ServiceResult> ApproveAsync(int id)
    {
        var item = await _db.Items.FirstOrDefaultAsync(i => i.Id == id);
        if (item is null)
        {
            return ServiceResult.Fail("گزارش پیدا نشد.");
        }

        if (!ItemRules.IsValidAdminTransition(item.Status, ItemStatus.Published))
        {
            return ServiceResult.Fail($"گزارشی با وضعیت «{UiStatusLabel(item.Status)}» قابل تأیید نیست.");
        }

        item.Status = ItemStatus.Published;
        item.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        await _notifications.NotifyAsync(
            item.UserId,
            "گزارش شما تأیید شد",
            $"گزارش {UiTypeLabel(item.Type)} «{item.Title}» تأیید شد و اکنون به‌صورت عمومی قابل مشاهده است.",
            relatedItemId: item.Id);

        return ServiceResult.Ok();
    }

    public async Task<ServiceResult> RejectAsync(int id, string? note)
    {
        var item = await _db.Items.FirstOrDefaultAsync(i => i.Id == id);
        if (item is null)
        {
            return ServiceResult.Fail("گزارش پیدا نشد.");
        }

        if (!ItemRules.IsValidAdminTransition(item.Status, ItemStatus.Rejected))
        {
            return ServiceResult.Fail($"گزارشی با وضعیت «{UiStatusLabel(item.Status)}» قابل رد کردن نیست.");
        }

        item.Status = ItemStatus.Rejected;
        item.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        var message = $"گزارش {UiTypeLabel(item.Type)} «{item.Title}» توسط مدیر رد شد."
            + (string.IsNullOrWhiteSpace(note) ? string.Empty : $" دلیل: {note.Trim()}");

        await _notifications.NotifyAsync(
            item.UserId,
            "گزارش شما رد شد",
            message,
            relatedItemId: item.Id);

        return ServiceResult.Ok();
    }

    public async Task<ServiceResult> CloseAsync(int id)
    {
        var item = await _db.Items.FirstOrDefaultAsync(i => i.Id == id);
        if (item is null)
        {
            return ServiceResult.Fail("گزارش پیدا نشد.");
        }

        if (!ItemRules.IsValidAdminTransition(item.Status, ItemStatus.Closed))
        {
            return ServiceResult.Fail($"آیتمی با وضعیت «{UiStatusLabel(item.Status)}» قابل بستن نیست.");
        }

        item.Status = ItemStatus.Closed;
        item.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return ServiceResult.Ok();
    }

    public async Task<ServiceResult> MarkReturnedAsync(int id)
    {
        var item = await _db.Items
            .Include(i => i.Claims)
            .FirstOrDefaultAsync(i => i.Id == id);

        if (item is null)
        {
            return ServiceResult.Fail("گزارش پیدا نشد.");
        }

        if (!ItemRules.IsValidAdminTransition(item.Status, ItemStatus.Returned))
        {
            return ServiceResult.Fail($"فقط آیتم‌های در وضعیت «مطالبه‌شده» می‌توانند بازگردانده‌شده علامت بخورند (وضعیت فعلی: {UiStatusLabel(item.Status)}).");
        }

        item.Status = ItemStatus.Returned;
        item.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        var approvedClaim = item.Claims.FirstOrDefault(c => c.Status == ClaimStatus.Approved);

        if (approvedClaim is not null)
        {
            await _notifications.NotifyAsync(
                approvedClaim.UserId,
                "وسیله به صاحبش بازگردانده شد",
                $"آفرین! وسیله «{item.Title}» که برایش ادعا ثبت کرده بودید تحویل داده شد و اکنون به‌عنوان بازگردانده‌شده علامت خورده است.",
                relatedClaimId: approvedClaim.Id);
        }

        await _notifications.NotifyAsync(
            item.UserId,
            "وسیله یافته‌شده شما بازگردانده شد",
            $"گزارش وسیله یافته‌شده «{item.Title}» به صاحبش تحویل داده شد. از کمک شما متشکریم!",
            relatedItemId: item.Id);

        return ServiceResult.Ok();
    }

    public async Task<IReadOnlyList<string>> GetLocationsAsync()
    {
        return await _db.Items
            .AsNoTracking()
            .Where(i => i.Status == ItemStatus.Published && i.Location != null)
            .Select(i => i.Location)
            .Distinct()
            .OrderBy(l => l)
            .ToListAsync();
    }

    private IQueryable<LostFoundItem> BuildPublicQuery(ItemSearchQuery query)
    {
        var items = _db.Items
            .AsNoTracking()
            .Include(i => i.Category)
            .Include(i => i.User)
            .Where(i => i.Status == ItemStatus.Published);

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim();
            items = items.Where(i => i.Title.Contains(term) || i.Description.Contains(term));
        }

        if (query.Type is ItemType type)
        {
            items = items.Where(i => i.Type == type);
        }

        if (query.CategoryId is int categoryId)
        {
            items = items.Where(i => i.CategoryId == categoryId);
        }

        if (!string.IsNullOrWhiteSpace(query.Location))
        {
            items = items.Where(i => i.Location == query.Location);
        }

        return items;
    }

    private static IQueryable<LostFoundItem> ApplySort(IQueryable<LostFoundItem> items, string? sortBy)
    {
        return string.Equals(sortBy, "oldest", StringComparison.OrdinalIgnoreCase)
            ? items.OrderBy(i => i.CreatedAt)
            : items.OrderByDescending(i => i.CreatedAt);
    }
}
