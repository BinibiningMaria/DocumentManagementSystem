using DocumentManagementSystem.Features.Data.Enums;
using DocumentManagementSystem.Features.Data.Models;

namespace DocumentManagementSystem.Features.Services.Interfaces;

public interface IUserService
{
    Task<List<User>> GetAllAsync();
    Task<List<User>> GetStaffUsersAsync();
    Task<int> CountAsync();
    Task<User?> AuthenticateAsync(string username, string password);
    Task<(bool Succeeded, string Message)> RegisterAsync(User user);
    Task<(bool Succeeded, string Message)> CreateAsync(User user);
    Task<(bool Succeeded, string Message)> UpdateAsync(User user);
    Task<(bool Succeeded, string Message)> DeleteAsync(int id, int? currentUserId);
}
