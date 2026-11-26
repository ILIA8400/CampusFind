using CampusFind.Core.Entities;
using CampusFind.Core.Models;

namespace CampusFind.Core.Interfaces;

/// <summary>Business operations for item categories.</summary>
public interface ICategoryService
{
    Task<IReadOnlyList<ItemCategory>> GetAllAsync();

    Task<IReadOnlyList<CategoryWithCount>> GetAllWithCountsAsync();

    Task<ItemCategory?> GetByIdAsync(int id);

    Task<bool> ExistsAsync(int id);

    Task<bool> NameInUseAsync(string name, int? excludeId = null);

    Task<ServiceResult> CreateAsync(string name, string? description);

    Task<ServiceResult> UpdateAsync(int id, string name, string? description);

    /// <summary>Categories with existing item reports cannot be deleted.</summary>
    Task<ServiceResult> DeleteAsync(int id);
}
