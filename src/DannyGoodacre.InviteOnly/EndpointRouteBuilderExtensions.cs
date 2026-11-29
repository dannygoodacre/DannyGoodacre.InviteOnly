using DannyGoodacre.InviteOnly.Endpoints;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;

namespace DannyGoodacre.InviteOnly;

/// <summary>
/// Maps the package's endpoints. Each method adds its routes under the group it is called on, so the caller chooses
/// the prefix and any conventions.
/// </summary>
public static class EndpointRouteBuilderExtensions
{
    extension(IEndpointRouteBuilder endpoints)
    {
        /// <summary>
        /// Maps <c>POST /sessions</c> (sign in), <c>DELETE /sessions</c> (sign out), and <c>POST /password-reset</c>.
        /// </summary>
        public RouteGroupBuilder MapSessionEndpoints()
            => endpoints.MapIdentityGroup(SessionEndpoints.Map);

        /// <summary>
        /// Maps <c>POST /users</c> (registration), <c>GET /users/me</c>, <c>PUT /users/me/password</c>, and
        /// <c>DELETE /users/{id}</c>.
        /// </summary>
        public RouteGroupBuilder MapUserEndpoints()
            => endpoints.MapIdentityGroup(UserEndpoints.Map);

        /// <summary>
        /// Maps the admin-only endpoints: the user list, enabling and disabling accounts, password reset tokens, admin
        /// membership, and the invite code.
        /// </summary>
        public RouteGroupBuilder MapAdminEndpoints()
            => endpoints.MapIdentityGroup(AdminEndpoints.Map);

        /// <summary>
        /// Maps the session, user, and admin endpoints under one parent group.
        /// </summary>
        public RouteGroupBuilder MapInviteOnlyEndpoints()
        {
            var group = endpoints.MapGroup("");

            group.MapSessionEndpoints();
            group.MapUserEndpoints();
            group.MapAdminEndpoints();

            return group;
        }

        private RouteGroupBuilder MapIdentityGroup(Action<RouteGroupBuilder> map)
        {
            var group = endpoints.MapGroup("");

            map(group);

            return group;
        }
    }
}
