namespace NoLemon.Api.Modules.Auth;

public record RegisterRequest(
    string Email,
    string FullName,
    string Password,
    UserRole Role);

public record LoginRequest(
    string Email,
    string Password);

public record UserResponse(
    Guid Id,
    string Email,
    string FullName,
    string Role);

public record AuthResponse(
    string AccessToken,
    DateTime ExpiresAtUtc,
    UserResponse User);
