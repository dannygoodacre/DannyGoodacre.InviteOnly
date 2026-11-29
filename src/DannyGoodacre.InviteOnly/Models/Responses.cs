namespace DannyGoodacre.InviteOnly.Models;

internal sealed record UserResponse(Guid Id, string Username, bool IsAdmin, bool IsEnabled);

/// <summary>
/// A password reset token for the admin to pass on to the user.
/// </summary>
internal sealed record PasswordResetTokenResponse(string Username, string Token);

internal sealed record InviteCodeResponse(Guid Code);
