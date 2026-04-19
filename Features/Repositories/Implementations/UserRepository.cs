using DocumentManagementSystem.Features.Data;
using DocumentManagementSystem.Features.Data.Enums;
using DocumentManagementSystem.Features.Data.Models;
using DocumentManagementSystem.Features.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DocumentManagementSystem.Features.Repositories.Implementations;

public class UserRepository(AppDbContext context) : IUserRepository
{
    public async Task<List<User>> GetAllAsync() =>
        await context.Users
            .OrderBy(x => x.Username)
            .ToListAsync();

    public async Task<List<User>> GetByRoleAsync(UserRole role) =>
        await context.Users
            .Where(x => x.Role == role)
            .OrderBy(x => x.Username)
            .ToListAsync();

    public async Task<User?> GetByIdAsync(int id) =>
        await context.Users.FirstOrDefaultAsync(x => x.Id == id);

    public async Task<User?> GetByUsernameAsync(string username) =>
        await context.Users.FirstOrDefaultAsync(x => x.Username == username);

    public async Task<User?> GetByEmailAsync(string email) =>
        await context.Users.FirstOrDefaultAsync(x => x.Email == email);

    public async Task AddAsync(User user)
    {
        context.Users.Add(user);
        await context.SaveChangesAsync();
    }

    public async Task UpdateAsync(User user)
    {
        context.Users.Update(user);
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(User user)
    {
        context.Users.Remove(user);
        await context.SaveChangesAsync();
    }

    public async Task<int> CountAsync() => await context.Users.CountAsync();

    public async Task<int> CountByRoleAsync(UserRole role) =>
        await context.Users.CountAsync(x => x.Role == role);

    public async Task<bool> ExistsWithUsernameAsync(string username, int excludeUserId) =>
        await context.Users.AnyAsync(x => x.Username == username && x.Id != excludeUserId);

    public async Task<bool> ExistsWithEmailAsync(string email, int excludeUserId) =>
        await context.Users.AnyAsync(x => x.Email == email && x.Id != excludeUserId);
}
