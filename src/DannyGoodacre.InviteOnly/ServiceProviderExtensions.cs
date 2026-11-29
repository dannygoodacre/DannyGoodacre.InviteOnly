using DannyGoodacre.InviteOnly.Accounts;
using DannyGoodacre.InviteOnly.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace DannyGoodacre.InviteOnly;

/// <summary>
/// Startup initialization for the package.
/// </summary>
public static class ServiceProviderExtensions
{
    extension(IServiceProvider serviceProvider)
    {
        /// <summary>
        /// Prepares the database at startup, in one transaction: ensures the <see cref="InviteOnlyDefaults.AdminRole"/>
        /// role and an invite code exist, and creates <see cref="InviteOnlyOptions.InitialAdmin"/> if no user
        /// has that username.
        /// </summary>
        /// <exception cref="InvalidOperationException">
        /// An Identity operation failed, or there is no enabled admin and
        /// <see cref="InviteOnlyOptions.InitialAdmin"/> is not set. Nothing is saved.
        /// </exception>
        public async Task InitializeInviteOnlyAsync(CancellationToken cancellationToken = default)
        {
            await using var scope = serviceProvider.CreateAsyncScope();

            var services = scope.ServiceProvider;

            var context = services.GetRequiredService<IIdentityContextAccessor>().Context;
            var userManager = services.GetRequiredService<UserManager<User>>();
            var roleManager = services.GetRequiredService<RoleManager<Role>>();
            var options = services.GetRequiredService<IOptions<InviteOnlyOptions>>().Value;

            await context.ExecuteInTransactionAsync(
                async token =>
                {
                    if (!await roleManager.RoleExistsAsync(InviteOnlyDefaults.AdminRole))
                    {
                        Check(await roleManager.CreateAsync(new Role { Name = InviteOnlyDefaults.AdminRole }));
                    }

                    if (await context.Set<InviteCode>().FindAsync([InviteCode.SingletonId], token) is null)
                    {
                        context.Add(new InviteCode { Code = Guid.NewGuid() });
                        await context.SaveChangesAsync(token);
                    }

                    await EnsureAdminAsync(userManager, options.InitialAdmin);

                    return true;
                },
                shouldCommit: committed => committed,
                cancellationToken);
        }
    }

    private static async Task EnsureAdminAsync(UserManager<User> userManager, InitialAdminOptions? initialAdmin)
    {
        if (initialAdmin is { Username.Length: > 0 } && await userManager.FindByNameAsync(initialAdmin.Username) is null)
        {
            var admin = new User { UserName = initialAdmin.Username };

            Check(await userManager.CreateAsync(admin, initialAdmin.Password));
            Check(await userManager.AddToRoleAsync(admin, InviteOnlyDefaults.AdminRole));
        }

        if (await userManager.CountEnabledAdminsAsync() == 0)
        {
            throw new InvalidOperationException(
                $"There is no enabled user in the '{InviteOnlyDefaults.AdminRole}' role. "
                + $"Set '{InviteOnlyOptions.SectionName}:{nameof(InviteOnlyOptions.InitialAdmin)}' to a username that is not taken to create one.");
        }
    }

    private static void Check(IdentityResult result)
    {
        if (!result.Succeeded)
        {
            throw new InvalidOperationException(
                "Identity initialization failed: "
                + string.Join(" ", result.Errors.Select(error => $"{error.Code}: {error.Description}")));
        }
    }
}
