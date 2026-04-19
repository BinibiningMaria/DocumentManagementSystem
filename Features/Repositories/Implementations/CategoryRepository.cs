using DocumentManagementSystem.Features.Data;
using DocumentManagementSystem.Features.Data.Models;
using DocumentManagementSystem.Features.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DocumentManagementSystem.Features.Repositories.Implementations;

public class CategoryRepository(AppDbContext context) : ICategoryRepository
{
    public async Task<List<Category>> GetAllAsync() =>
        await context.Categories
            .Include(x => x.Documents)
            .OrderBy(x => x.Name)
            .ToListAsync();

    public async Task<Category?> GetByIdAsync(int id) =>
        await context.Categories
            .Include(x => x.Documents)
            .FirstOrDefaultAsync(x => x.Id == id);

    public async Task<Category?> GetByNameAsync(string name) =>
        await context.Categories.FirstOrDefaultAsync(x => x.Name == name);

    public async Task AddAsync(Category category)
    {
        context.Categories.Add(category);
        await context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Category category)
    {
        context.Categories.Update(category);
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Category category)
    {
        context.Categories.Remove(category);
        await context.SaveChangesAsync();
    }

    public async Task<int> CountAsync() => await context.Categories.CountAsync();
}
