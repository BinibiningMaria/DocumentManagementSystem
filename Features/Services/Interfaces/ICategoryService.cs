using DocumentManagementSystem.Features.Data.Models;

namespace DocumentManagementSystem.Features.Services.Interfaces;

public interface ICategoryService
{
    Task<List<Category>> GetAllAsync();
    Task<int> CountAsync();
    Task CreateAsync(Category category);
    Task UpdateAsync(Category category);
    Task DeleteAsync(int id);
}
