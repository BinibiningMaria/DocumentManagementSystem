using DocumentManagementSystem.Features.Data.Enums;
using DocumentManagementSystem.Features.Data.Models;

namespace DocumentManagementSystem.Features.Services.Interfaces;

public interface IDocumentService
{
    Task<List<Document>> GetVisibleDocumentsAsync(UserRole role, int? userId);
    Task<int> CountAsync();
    Task CreateAsync(Document document, UserRole role, int? userId);
    Task UpdateAsync(Document document, UserRole role, int? userId);
    Task DeleteAsync(int id, UserRole role, int? userId);
}
