using DannyGoodacre.InviteOnly.Data;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;

namespace DannyGoodacre.InviteOnly;

/// <summary>
/// Registers the package's services.
/// </summary>
public static class ServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        /// <summary>
        /// Registers ASP.NET Core Identity with the EF Core stores on <typeparamref name="TContext"/>, cookie sign-in,
        /// and the <see cref="InviteOnlyDefaults.AdminPolicy"/> policy. Configure Identity itself afterward with the
        /// usual <c>Configure</c> for <see cref="IdentityOptions"/> and <c>ConfigureApplicationCookie</c>.
        /// </summary>
        /// <param name="configuration">
        /// The application configuration. <see cref="InviteOnlyOptions"/> is bound from its <c>InviteOnly</c>
        /// section.
        /// </param>
        /// <param name="configure">Configures <see cref="InviteOnlyOptions"/> after binding.</param>
        /// <returns>Identity's own builder, for further standard Identity configuration.</returns>
        public IdentityBuilder AddInviteOnly<TContext>(
            IConfiguration? configuration = null,
            Action<InviteOnlyOptions>? configure = null)
            where TContext : InviteOnlyContext
        {
            var optionsBuilder = services.AddOptions<InviteOnlyOptions>();

            if (configuration is not null)
            {
                optionsBuilder.Bind(configuration.GetSection(InviteOnlyOptions.SectionName));
            }

            if (configure is not null)
            {
                optionsBuilder.Configure(configure);
            }

            optionsBuilder
                .Validate(
                    options => options.SecurityStampValidationIntervalMinutes >= 0,
                    $"{nameof(InviteOnlyOptions.SecurityStampValidationIntervalMinutes)} cannot be negative.")
                .ValidateOnStart();

            var identity = services.AddIdentityCore<User>()
                .AddRoles<Role>()
                .AddEntityFrameworkStores<TContext>()
                .AddSignInManager()
                .AddTokenProvider<DataProtectorTokenProvider<User>>(TokenOptions.DefaultProvider);

            services.AddOptions<SecurityStampValidatorOptions>()
                .Configure<IOptions<InviteOnlyOptions>>((stamp, provider) =>
                    stamp.ValidationInterval = TimeSpan.FromMinutes(provider.Value.SecurityStampValidationIntervalMinutes));

            services.AddAuthentication(IdentityConstants.ApplicationScheme)
                .AddIdentityCookies();

            // These are API endpoints, so answer with status codes instead of redirecting to a login page.
            services.ConfigureApplicationCookie(options =>
            {
                options.Events.OnRedirectToLogin = context => SetStatusCode(context, StatusCodes.Status401Unauthorized);
                options.Events.OnRedirectToAccessDenied = context => SetStatusCode(context, StatusCodes.Status403Forbidden);
            });

            services.AddAuthorizationBuilder()
                .AddPolicy(InviteOnlyDefaults.AdminPolicy, policy => policy.RequireRole(InviteOnlyDefaults.AdminRole));

            services.TryAddSingleton(TimeProvider.System);
            services.AddScoped<IIdentityContextAccessor, IdentityContextAccessor<TContext>>();

            return identity;
        }
    }

    private static Task SetStatusCode(RedirectContext<CookieAuthenticationOptions> context, int statusCode)
    {
        context.Response.StatusCode = statusCode;
        return Task.CompletedTask;
    }
}
