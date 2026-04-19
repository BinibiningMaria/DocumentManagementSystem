namespace DocumentManagementSystem.Features.Helpers;

public sealed class LoginFormRequest
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string? ReturnUrl { get; set; }
}
