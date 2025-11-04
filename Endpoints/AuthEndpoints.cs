using ExpenseTracker.Application.Features.Auth.Commands;
using MediatR;

namespace ExpenseTracker.API.Endpoints
{
    public static class AuthEndpoints
    {
        public static void MapAuthEndpoints(this IEndpointRouteBuilder app)
        {
            // ✅ Register
            app.MapPost("/api/auth/register", async (IMediator mediator, RegisterUserCommand command) =>
            {
                var userId = await mediator.Send(command);
                return Results.Ok(ApiResponse<int>.SuccessResponse(userId, "User registered successfully"));
            });

            // ✅ Login
            app.MapPost("/api/auth/login", async (IMediator mediator, LoginCommand command) =>
            {
                var result = await mediator.Send(command);
                return Results.Ok(ApiResponse<object>.SuccessResponse(result, "Login successful"));
            });
        }
    }
}
