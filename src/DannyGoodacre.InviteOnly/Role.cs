using Microsoft.AspNetCore.Identity;

namespace DannyGoodacre.InviteOnly;

/// <summary>
/// A role. The package uses one, <see cref="InviteOnlyDefaults.AdminRole"/>.
/// </summary>
public sealed class Role : IdentityRole<Guid>;
