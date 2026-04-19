using DocumentManagementSystem.Features.Data.Enums;
using DocumentManagementSystem.Features.Data.Models;

namespace DocumentManagementSystem.Features.Repositories.Interfaces;

public interface IUserRepository
{
    Task<List<User>> GetAllAsync();
    Task<List<User>> GetByRoleAsync(UserRole role);
    Task<User?> GetByIdAsync(int id);
    Task<User?> GetByUsernameAsync(string username);
    Task<User?> GetByEmailAsync(string email);
    Task AddAsync(User user);
    Task UpdateAsync(User user);
    Task DeleteAsync(User user);
    Task<int> CountAsync();
    Task<int> CountByRoleAsync(UserRole role);
    Task<bool> ExistsWithUsernameAsync(string username, int excludeUserId);
    Task<bool> ExistsWithEmailAsync(string email, int excludeUserId);
}
