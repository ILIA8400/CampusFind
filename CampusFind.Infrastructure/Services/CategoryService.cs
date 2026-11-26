using CampusFind.Infrastructure.Data;
using CampusFind.Core.Entities;
using CampusFind.Core.Interfaces;
using CampusFind.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace CampusFind.Infrastructure.Services;

/// <summary>Item category management.</summary>
public class CategoryService : ICategoryService
{
    private readonly ApplicationDbContext _db;

    public CategoryService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<ItemCategory>> GetAllAsync()
    {
        return await _db.Categories
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<CategoryWithCount>> GetAllWithCountsAsync()
    {
        return await _db.Categories
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .Select(c => new CategoryWithCount(c, c.Items.Count))
            .ToListAsync();
    }

    public async Task<ItemCategory?> GetByIdAsync(int id)
    {
        return await _db.Categories
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _db.Categories.AsNoTracking().AnyAsync(c => c.Id == id);
    }

    public async Task<bool> NameInUseAsync(string name, int? excludeId = null)
    {
        var normalized = name.Trim();
        return await _db.Categories
            .AsNoTracking()
            .AnyAsync(c => c.Name == normalized && (excludeId == null || c.Id != excludeId));
    }

    public async Task<ServiceResult> CreateAsync(string name, string? description)
    {
        var trimmed = name.Trim();
        if (string.IsNullOrEmpty(trimmed))
        {
            return ServiceResult.Fail("نام دسته‌بندی الزامی است.");
        }

        if (await NameInUseAsync(trimmed))
        {
            return ServiceResult.Fail($"دسته‌بندی با نام «{trimmed}» از قبل وجود دارد.");
        }

        _db.Categories.Add(new ItemCategory
        {
            Name = trimmed,
            Description = description?.Trim(),
            CreatedAt = DateTime.UtcNow
        });

        await _db.SaveChangesAsync();
        return ServiceResult.Ok();
    }

    public async Task<ServiceResult> UpdateAsync(int id, string name, string? description)
    {
        var category = await _db.Categories.FirstOrDefaultAsync(c => c.Id == id);
        if (category is null)
        {
            return ServiceResult.Fail("دسته‌بندی پیدا نشد.");
        }

        var trimmed = name.Trim();
        if (string.IsNullOrEmpty(trimmed))
        {
            return ServiceResult.Fail("نام دسته‌بندی الزامی است.");
        }

        if (await NameInUseAsync(trimmed, excludeId: id))
        {
            return ServiceResult.Fail($"دسته‌بندی با نام «{trimmed}» از قبل وجود دارد.");
        }

        category.Name = trimmed;
        category.Description = description?.Trim();
        await _db.SaveChangesAsync();
        return ServiceResult.Ok();
    }

    public async Task<ServiceResult> DeleteAsync(int id)
    {
        var category = await _db.Categories
            .Include(c => c.Items)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (category is null)
        {
            return ServiceResult.Fail("دسته‌بندی پیدا نشد.");
        }

        if (category.Items.Count > 0)
        {
            return ServiceResult.Fail("این دسته‌بندی چون هنوز شامل گزارش آیتم است، قابل حذف نیست.");
        }

        _db.Categories.Remove(category);
        await _db.SaveChangesAsync();
        return ServiceResult.Ok();
    }
}
