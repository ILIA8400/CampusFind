using CampusFind.Infrastructure.Data;
using CampusFind.Core.Entities;
using CampusFind.Core.Enums;
using CampusFind.Core.Interfaces;
using CampusFind.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace CampusFind.Infrastructure.Services;

/// <summary>Ownership claim business logic, including the claim review workflow.</summary>
public class ClaimService : IClaimService
{
    private readonly ApplicationDbContext _db;
    private readonly INotificationService _notifications;

    public ClaimService(ApplicationDbContext db, INotificationService notifications)
    {
        _db = db;
        _notifications = notifications;
    }

    private static string UiStatusLabel(ClaimStatus status) => status switch
    {
        ClaimStatus.Pending => "در انتظار بررسی",
        ClaimStatus.Approved => "تأییدشده",
        ClaimStatus.Rejected => "ردشده",
        _ => status.ToString()
    };

    private static string UiItemStatusLabel(ItemStatus status) => status switch
    {
        ItemStatus.Pending => "در انتظار تأیید",
        ItemStatus.Published => "منتشرشده",
        ItemStatus.Rejected => "ردشده",
        ItemStatus.Claimed => "مطالبه‌شده",
        ItemStatus.Returned => "بازگردانده‌شده",
        ItemStatus.Closed => "بسته‌شده",
        _ => status.ToString()
    };

    public async Task<ServiceResult> SubmitAsync(int itemId, string userId, string proofDescription)
    {
        var item = await _db.Items
            .AsNoTracking()
            .FirstOrDefaultAsync(i => i.Id == itemId);

        if (item is null)
        {
            return ServiceResult.Fail("آیتم پیدا نشد.");
        }

        if (!ClaimRules.ItemAcceptsClaims(item))
        {
            return ServiceResult.Fail("این آیتم در حال حاضر پذیرای ادعای مالکیت نیست.");
        }

        if (ClaimRules.IsOwnReport(item, userId))
        {
            return ServiceResult.Fail("نمی‌توانید برای گزارش خودتان ادعای مالکیت ثبت کنید.");
        }

        var hasBlockingClaim = await _db.Claims
            .AsNoTracking()
            .AnyAsync(c => c.ItemId == itemId
                && c.UserId == userId
                && (c.Status == ClaimStatus.Pending || c.Status == ClaimStatus.Approved));

        if (hasBlockingClaim)
        {
            return ServiceResult.Fail("شما قبلاً برای این آیتم ادعای در انتظار بررسی یا تأییدشده ثبت کرده‌اید.");
        }

        var itemHasApprovedClaim = await _db.Claims
            .AsNoTracking()
            .AnyAsync(c => c.ItemId == itemId && c.Status == ClaimStatus.Approved);

        if (itemHasApprovedClaim)
        {
            return ServiceResult.Fail("برای این آیتم قبلاً ادعای مالکیت تأیید شده است.");
        }

        _db.Claims.Add(new OwnershipClaim
        {
            ItemId = itemId,
            UserId = userId,
            ProofDescription = proofDescription.Trim(),
            Status = ClaimStatus.Pending,
            CreatedAt = DateTime.UtcNow
        });

        await _db.SaveChangesAsync();

        await _notifications.NotifyAsync(
            item.UserId,
            "ادعای جدیدی برای وسیله شما ثبت شد",
            $"کاربر دیگری برای وسیله یافته‌شده «{item.Title}» ادعای مالکیت ثبت کرده است.",
            relatedItemId: item.Id);

        return ServiceResult.Ok();
    }

    public async Task<IReadOnlyList<OwnershipClaim>> GetUserClaimsAsync(string userId)
    {
        return await _db.Claims
            .AsNoTracking()
            .Include(c => c.Item)
                .ThenInclude(i => i!.Category)
            .Where(c => c.UserId == userId)
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync();
    }

    public Task<OwnershipClaim?> GetUserClaimAsync(int claimId, string userId)
    {
        return _db.Claims
            .AsNoTracking()
            .Include(c => c.Item)
                .ThenInclude(i => i!.Category)
            .Include(c => c.User)
            .FirstOrDefaultAsync(c => c.Id == claimId && c.UserId == userId);
    }

    public Task<OwnershipClaim?> GetClaimAsync(int claimId)
    {
        return _db.Claims
            .AsNoTracking()
            .Include(c => c.Item)
                .ThenInclude(i => i!.Category)
            .Include(c => c.Item)
                .ThenInclude(i => i!.User)
            .Include(c => c.User)
            .FirstOrDefaultAsync(c => c.Id == claimId);
    }

    public async Task<PagedResult<OwnershipClaim>> AdminSearchAsync(ClaimSearchQuery query)
    {
        var page = Math.Max(query.Page, 1);
        var pageSize = Math.Clamp(query.PageSize, 1, 50);

        var claims = _db.Claims
            .AsNoTracking()
            .Include(c => c.Item)
            .Include(c => c.User)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim();
            claims = claims.Where(c =>
                c.Item!.Title.Contains(term) ||
                c.User!.FullName.Contains(term) ||
                c.User!.Email!.Contains(term));
        }

        if (query.Status is ClaimStatus status)
        {
            claims = claims.Where(c => c.Status == status);
        }

        var totalCount = await claims.CountAsync();
        var results = await claims
            .OrderByDescending(c => c.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResult<OwnershipClaim>(results, page, pageSize, totalCount);
    }

    public async Task<IReadOnlyList<OwnershipClaim>> GetItemClaimsAsync(int itemId)
    {
        return await _db.Claims
            .AsNoTracking()
            .Include(c => c.User)
            .Where(c => c.ItemId == itemId)
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync();
    }

    public Task<OwnershipClaim?> GetActiveUserClaimForItemAsync(int itemId, string userId)
    {
        return _db.Claims
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.ItemId == itemId
                && c.UserId == userId
                && (c.Status == ClaimStatus.Pending || c.Status == ClaimStatus.Approved));
    }

    public async Task<ServiceResult> ApproveAsync(int claimId, string? adminNote)
    {
        await using var transaction = await _db.Database.BeginTransactionAsync();

        var claim = await _db.Claims
            .Include(c => c.Item)
            .FirstOrDefaultAsync(c => c.Id == claimId);

        if (claim is null)
        {
            return ServiceResult.Fail("ادعا پیدا نشد.");
        }

        if (claim.Status != ClaimStatus.Pending)
        {
            return ServiceResult.Fail($"فقط ادعاهای در انتظار بررسی قابل تأیید هستند (وضعیت فعلی: {UiStatusLabel(claim.Status)}).");
        }

        var item = claim.Item!;

        if (item.Status != ItemStatus.Published)
        {
            return ServiceResult.Fail($"آیتم مرتبط پذیرای ادعا نیست (وضعیت فعلی: {UiItemStatusLabel(item.Status)}).");
        }

        var now = DateTime.UtcNow;

        claim.Status = ClaimStatus.Approved;
        claim.ReviewedAt = now;
        claim.AdminNote = string.IsNullOrWhiteSpace(adminNote) ? claim.AdminNote : adminNote.Trim();

        item.Status = ItemStatus.Claimed;
        item.UpdatedAt = now;

        // An item cannot have more than one approved claim: auto-reject the other pending ones.
        var otherPendingClaims = await _db.Claims
            .Where(c => c.ItemId == item.Id && c.Status == ClaimStatus.Pending && c.Id != claim.Id)
            .ToListAsync();

        foreach (var other in otherPendingClaims)
        {
            other.Status = ClaimStatus.Rejected;
            other.ReviewedAt = now;
            other.AdminNote = "به‌طور خودکار رد شد؛ چون ادعای مالکیت دیگری برای این آیتم تأیید شده است.";
        }

        await _db.SaveChangesAsync();
        await transaction.CommitAsync();

        await _notifications.NotifyAsync(
            claim.UserId,
            "ادعای شما تأیید شد",
            $"خبر خوب! ادعای مالکیت شما برای «{item.Title}» تأیید شد. لطفاً برای دریافت وسیله با مدیریت دانشگاه هماهنگ کنید.",
            relatedClaimId: claim.Id);

        await _notifications.NotifyAsync(
            item.UserId,
            "ادعایی روی وسیله شما تأیید شد",
            $"ادعای مالکیتی برای وسیله یافته‌شده «{item.Title}» تأیید شد. لطفاً وسیله را به مدیریت دانشگاه تحویل دهید تا به صاحبش برسد.",
            relatedItemId: item.Id);

        foreach (var other in otherPendingClaims)
        {
            await _notifications.NotifyAsync(
                other.UserId,
                "ادعای شما رد شد",
                $"ادعای مالکیت شما برای «{item.Title}» به‌طور خودکار رد شد؛ چون ادعای دیگری برای این آیتم تأیید شده است.",
                relatedClaimId: other.Id);
        }

        return ServiceResult.Ok();
    }

    public async Task<ServiceResult> RejectAsync(int claimId, string adminNote)
    {
        if (string.IsNullOrWhiteSpace(adminNote))
        {
            return ServiceResult.Fail("برای رد کردن یک ادعا، نوشتن یادداشت مدیر الزامی است.");
        }

        var claim = await _db.Claims
            .Include(c => c.Item)
            .FirstOrDefaultAsync(c => c.Id == claimId);

        if (claim is null)
        {
            return ServiceResult.Fail("ادعا پیدا نشد.");
        }

        if (claim.Status != ClaimStatus.Pending)
        {
            return ServiceResult.Fail($"فقط ادعاهای در انتظار بررسی قابل رد کردن هستند (وضعیت فعلی: {UiStatusLabel(claim.Status)}).");
        }

        claim.Status = ClaimStatus.Rejected;
        claim.ReviewedAt = DateTime.UtcNow;
        claim.AdminNote = adminNote.Trim();
        await _db.SaveChangesAsync();

        await _notifications.NotifyAsync(
            claim.UserId,
            "ادعای شما رد شد",
            $"ادعای مالکیت شما برای «{claim.Item!.Title}» رد شد. یادداشت مدیر: {claim.AdminNote}",
            relatedClaimId: claim.Id);

        return ServiceResult.Ok();
    }

    public async Task<ServiceResult> DeleteAsync(int claimId)
    {
        var claim = await _db.Claims.FirstOrDefaultAsync(c => c.Id == claimId);
        if (claim is null)
        {
            return ServiceResult.Fail("ادعا پیدا نشد.");
        }

        _db.Claims.Remove(claim);
        await _db.SaveChangesAsync();
        return ServiceResult.Ok();
    }
}
