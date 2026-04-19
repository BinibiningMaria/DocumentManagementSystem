using DocumentManagementSystem.Features.Data;
using DocumentManagementSystem.Features.Data.Models;
using DocumentManagementSystem.Features.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DocumentManagementSystem.Features.Repositories.Implementations;

public class DocumentRepository(AppDbContext context) : IDocumentRepository
{
    public async Task<List<Document>> GetAllAsync() =>
        await context.Documents
            .Include(x => x.Category)
            .Include(x => x.AssignedUser)
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync();

    public async Task<List<Document>> GetByAssignedUserIdAsync(int userId) =>
        await context.Documents
            .Include(x => x.Category)
            .Include(x => x.AssignedUser)
            .Where(x => x.AssignedUserId == userId)
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync();

    public async Task<Document?> GetByIdAsync(int id) =>
        await context.Documents
            .Include(x => x.Category)
            .Include(x => x.AssignedUser)
            .FirstOrDefaultAsync(x => x.Id == id);

    public async Task AddAsync(Document document)
    {
        context.Documents.Add(document);
        await context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Document document)
    {
        context.Documents.Update(document);
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Document document)
    {
        context.Documents.Remove(document);
        await context.SaveChangesAsync();
    }

    public async Task<int> CountAsync() => await context.Documents.CountAsync();
}
