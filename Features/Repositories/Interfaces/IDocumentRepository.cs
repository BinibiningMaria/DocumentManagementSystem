using DocumentManagementSystem.Features.Data.Models;

namespace DocumentManagementSystem.Features.Repositories.Interfaces;

public interface IDocumentRepository
{
    Task<List<Document>> GetAllAsync();
    Task<List<Document>> GetByAssignedUserIdAsync(int userId);
    Task<Document?> GetByIdAsync(int id);
    Task AddAsync(Document document);
    Task UpdateAsync(Document document);
    Task DeleteAsync(Document document);
    Task<int> CountAsync();
}
