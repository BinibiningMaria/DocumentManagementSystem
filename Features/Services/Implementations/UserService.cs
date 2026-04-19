using DocumentManagementSystem.Features.Data.Enums;
using DocumentManagementSystem.Features.Data.Models;
using DocumentManagementSystem.Features.Repositories.Interfaces;
using DocumentManagementSystem.Features.Services.Interfaces;

namespace DocumentManagementSystem.Features.Services.Implementations;

public class UserService(IUserRepository userRepository) : IUserService
{
    public Task<List<User>> GetAllAsync() => userRepository.GetAllAsync();

    public Task<List<User>> GetStaffUsersAsync() => userRepository.GetByRoleAsync(UserRole.Staff);

    public Task<int> CountAsync() => userRepository.CountAsync();

    public async Task<User?> AuthenticateAsync(string username, string password)
    {
        var user = await userRepository.GetByUsernameAsync(username.Trim());
        if (user is null)
        {
            return null;
        }

        var trimmedPassword = password.Trim();
        return user.Password == trimmedPassword ? user : null;
    }

    public Task<(bool Succeeded, string Message)> RegisterAsync(User user) =>
        CreateInternalAsync(user, "Registration completed. You can now sign in.");

    public Task<(bool Succeeded, string Message)> CreateAsync(User user) =>
        CreateInternalAsync(user, "User created successfully.");

    public async Task<(bool Succeeded, string Message)> UpdateAsync(User user)
    {
        var existing = await userRepository.GetByIdAsync(user.Id);
        if (existing is null)
        {
            return (false, "User not found.");
        }

        var trimmedUsername = user.Username.Trim();
        var trimmedEmail = user.Email.Trim();

        var usernameTakenByAnother = await userRepository.ExistsWithUsernameAsync(trimmedUsername, user.Id);
        if (usernameTakenByAnother)
        {
            return (false, "Username is already in use.");
        }

        var emailTakenByAnother = await userRepository.ExistsWithEmailAsync(trimmedEmail, user.Id);
        if (emailTakenByAnother)
        {
            return (false, "Email is already in use.");
        }

        existing.Username = trimmedUsername;
        existing.Email = trimmedEmail;
        existing.FirstName = user.FirstName.Trim();
        existing.LastName = user.LastName.Trim();
        existing.Role = user.Role;

        if (!string.IsNullOrWhiteSpace(user.Password))
        {
            existing.Password = user.Password.Trim();
        }

        await userRepository.UpdateAsync(existing);
        return (true, "User updated successfully.");
    }

    public async Task<(bool Succeeded, string Message)> DeleteAsync(int id, int? currentUserId)
    {
        if (currentUserId == id)
        {
            return (false, "You cannot delete the account you are currently using.");
        }

        var existing = await userRepository.GetByIdAsync(id);
        if (existing is null)
        {
            return (false, "User not found.");
        }

        if (existing.Role == UserRole.Admin)
        {
            var adminCount = await userRepository.CountByRoleAsync(UserRole.Admin);
            if (adminCount <= 1)
            {
                return (false, "At least one admin account must remain in the system.");
            }
        }

        await userRepository.DeleteAsync(existing);
        return (true, "User deleted successfully.");
    }

    private async Task<(bool Succeeded, string Message)> CreateInternalAsync(User user, string successMessage)
    {
        if (string.IsNullOrWhiteSpace(user.Username) ||
            string.IsNullOrWhiteSpace(user.Email) ||
            string.IsNullOrWhiteSpace(user.FirstName) ||
            string.IsNullOrWhiteSpace(user.LastName) ||
            string.IsNullOrWhiteSpace(user.Password))
        {
            return (false, "Username, email, first name, last name, and password are required.");
        }

        var existing = await userRepository.GetByUsernameAsync(user.Username.Trim());
        if (existing is not null)
        {
            return (false, "Username is already in use.");
        }

        var existingEmail = await userRepository.GetByEmailAsync(user.Email.Trim());
        if (existingEmail is not null)
        {
            return (false, "Email is already in use.");
        }

        user.Username = user.Username.Trim();
        user.Email = user.Email.Trim();
        user.FirstName = user.FirstName.Trim();
        user.LastName = user.LastName.Trim();
        user.Password = user.Password.Trim();

        await userRepository.AddAsync(user);
        return (true, successMessage);
    }
}
