using DocumentManagementSystem.Features.Data.Enums;
using DocumentManagementSystem.Features.Data.Models;
using DocumentManagementSystem.Features.Repositories.Interfaces;
using DocumentManagementSystem.Features.Services.Interfaces;

namespace DocumentManagementSystem.Features.Services.Implementations;

public class DocumentService(IDocumentRepository documentRepository) : IDocumentService
{
    public async Task<List<Document>> GetVisibleDocumentsAsync(UserRole role, int? userId)
    {
        if (role == UserRole.Admin)
        {
            return await documentRepository.GetAllAsync();
        }

        return userId.HasValue
            ? await documentRepository.GetByAssignedUserIdAsync(userId.Value)
            : new List<Document>();
    }

    public Task<int> CountAsync() => documentRepository.CountAsync();

    public async Task CreateAsync(Document document, UserRole role, int? userId)
    {
        document.Title = document.Title.Trim();
        document.Description = document.Description?.Trim();
        document.CreatedAt = DateTime.UtcNow;

        if (role == UserRole.Staff)
        {
            document.AssignedUserId = userId;
        }

        await documentRepository.AddAsync(document);
    }

    public async Task UpdateAsync(Document document, UserRole role, int? userId)
    {
        var existing = await documentRepository.GetByIdAsync(document.Id)
            ?? throw new InvalidOperationException("Document not found.");

        EnsureAccess(existing, role, userId);

        existing.Title = document.Title.Trim();
        existing.Description = document.Description?.Trim();
        existing.CategoryId = document.CategoryId;

        if (role == UserRole.Admin)
        {
            existing.AssignedUserId = document.AssignedUserId;
        }

        await documentRepository.UpdateAsync(existing);
    }

    public async Task DeleteAsync(int id, UserRole role, int? userId)
    {
        var existing = await documentRepository.GetByIdAsync(id)
            ?? throw new InvalidOperationException("Document not found.");

        EnsureAccess(existing, role, userId);
        await documentRepository.DeleteAsync(existing);
    }

    private static void EnsureAccess(Document document, UserRole role, int? userId)
    {
        if (role == UserRole.Admin)
        {
            return;
        }

        if (!userId.HasValue || document.AssignedUserId != userId)
        {
            throw new InvalidOperationException("You can only manage documents assigned to your account.");
        }
    }
}
