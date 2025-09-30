using CleanArchitecture.WebApi.Infrastructure.Identity;

namespace CleanArchitecture.WebApi.Web.Endpoints;

public class Users : EndpointGroupBase
{
    public override void Map(RouteGroupBuilder app)
    {
        _ = app.MapGroup(this.GroupName ?? string.Empty)
            .MapIdentityApi<ApplicationUser>();
    }
}
