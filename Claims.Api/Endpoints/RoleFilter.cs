namespace Claims.Api.Endpoints;

public static class RoleFilter
{
    // Stand-in for real auth: caller sends header  X-Role: staff  or  X-Role: claimant
    public static RouteHandlerBuilder RequireRole(this RouteHandlerBuilder b, string role) =>
        b.AddEndpointFilter(async (ctx, next) =>
            string.Equals(ctx.HttpContext.Request.Headers["X-Role"], role, StringComparison.OrdinalIgnoreCase)
                ? await next(ctx)
                : Results.StatusCode(403));
}