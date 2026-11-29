namespace DannyGoodacre.InviteOnly;

/// <summary>
/// The package's own options, bound from the <c>InviteOnly</c> configuration section. Everything else is configured
/// through ASP.NET Core Identity's own options.
/// </summary>
public sealed class InviteOnlyOptions
{
    /// <summary>
    /// The configuration section these options are bound from.
    /// </summary>
    public const string SectionName = "InviteOnly";

    /// <summary>
    /// The account created by <see cref="ServiceProviderExtensions.InitializeInviteOnlyAsync"/> when no user with
    /// this username exists. It can be removed from configuration after the first run.
    /// </summary>
    public InitialAdminOptions? InitialAdmin { get; set; }

    /// <summary>
    /// How often, in minutes, a signed-in user's cookie is checked against the database. Disabling, password changes,
    /// and admin changes reach existing sessions within this interval. Zero checks on every request.
    /// </summary>
    public int SecurityStampValidationIntervalMinutes { get; set; } = 1;
}

/// <summary>
/// The first admin, created at startup by <see cref="ServiceProviderExtensions.InitializeInviteOnlyAsync"/>.
/// </summary>
public sealed class InitialAdminOptions
{
    /// <summary>
    /// The admin's username. Nothing is created when it is empty.
    /// </summary>
    public string Username { get; set; } = "";

    /// <summary>
    /// The admin's password, which must satisfy Identity's password rules.
    /// </summary>
    public string Password { get; set; } = "";
}
