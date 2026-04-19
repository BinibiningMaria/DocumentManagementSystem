using DocumentManagementSystem.Features.Data.Models;
using DocumentManagementSystem.Features.Repositories.Interfaces;
using DocumentManagementSystem.Features.Services.Interfaces;

namespace DocumentManagementSystem.Features.Services.Implementations;

public class CategoryService(ICategoryRepository categoryRepository) : ICategoryService
{
    public Task<List<Category>> GetAllAsync() => categoryRepository.GetAllAsync();

    public Task<int> CountAsync() => categoryRepository.CountAsync();

    public async Task CreateAsync(Category category)
    {
        category.Name = NormalizeName(category.Name);
        await EnsureNameIsAvailableAsync(category.Name);
        await categoryRepository.AddAsync(category);
    }

    public async Task UpdateAsync(Category category)
    {
        category.Name = NormalizeName(category.Name);
        var existing = await categoryRepository.GetByIdAsync(category.Id)
            ?? throw new InvalidOperationException("Category not found.");

        var duplicate = await categoryRepository.GetByNameAsync(category.Name);
        if (duplicate is not null && duplicate.Id != category.Id)
        {
            throw new InvalidOperationException("Category name is already in use.");
        }

        existing.Name = category.Name;
        await categoryRepository.UpdateAsync(existing);
    }

    public async Task DeleteAsync(int id)
    {
        var existing = await categoryRepository.GetByIdAsync(id)
            ?? throw new InvalidOperationException("Category not found.");

        if (existing.Documents.Any())
        {
            throw new InvalidOperationException("This category is assigned to existing documents and cannot be deleted.");
        }

        await categoryRepository.DeleteAsync(existing);
    }

    private async Task EnsureNameIsAvailableAsync(string name)
    {
        var existing = await categoryRepository.GetByNameAsync(name);
        if (existing is not null)
        {
            throw new InvalidOperationException("Category name is already in use.");
        }
    }

    private static string NormalizeName(string? name)
    {
        var normalized = name?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(normalized))
        {
            throw new InvalidOperationException("Category name is required.");
        }

        return normalized;
    }
}
