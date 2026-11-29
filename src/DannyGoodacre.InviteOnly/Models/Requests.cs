namespace DannyGoodacre.InviteOnly.Models;

internal sealed record SignInRequest(string Username, string Password, bool RememberMe = false);

internal sealed record PasswordResetRequest(string Username, string Token, string NewPassword);

internal sealed record RegistrationRequest(string Username, string Password, string InviteCode);

internal sealed record ChangePasswordRequest(string CurrentPassword, string NewPassword);
