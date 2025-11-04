using ExpenseTracker.Application.Features.Categories.Commands;
using ExpenseTracker.Application.Features.Categories.Queries;
using ExpenseTracker.API;
using ExpenseTracker.API.Middleware;
using MediatR;

namespace ExpenseTracker.API.Endpoints
{
    public static class CategoryEndpoints
    {
        public static void MapCategoryEndpoints(this IEndpointRouteBuilder app)
        {
            // ✅ Get all
            app.MapGet("/api/categories", async (IMediator mediator) =>
            {
                var result = await mediator.Send(new GetAllCategoriesQuery());
                return Results.Ok(ApiResponse<object>.SuccessResponse(result, "Categories fetched successfully"));
            });

            // ✅ Get by Id
            app.MapGet("/api/categories/{id}", async (IMediator mediator, int id) =>
            {
                var result = await mediator.Send(new GetCategoryByIdQuery { Id = id });
                if (result == null)
                    return Results.NotFound(ApiResponse<object>.FailResponse($"Category with Id {id} not found"));

                return Results.Ok(ApiResponse<object>.SuccessResponse(result, "Category fetched successfully"));
            });

            // ✅ Create
            app.MapPost("/api/categories", async (IMediator mediator, CreateCategoryCommand command) =>
            {
                if (string.IsNullOrWhiteSpace(command.Name))
                    return Results.BadRequest(ApiResponse<object>.FailResponse("Category name is required"));

                var id = await mediator.Send(command);
                return Results.Ok(ApiResponse<int>.SuccessResponse(id, "Category created successfully"));
            });

            // ✅ Update
            app.MapPut("/api/categories/{id}", async (IMediator mediator, int id, UpdateCategoryCommand command) =>
            {
                if (id != command.Id)
                    return Results.BadRequest(ApiResponse<object>.FailResponse("Id mismatch in request"));

                var updated = await mediator.Send(command);
                if (!updated)
                    return Results.NotFound(ApiResponse<object>.FailResponse($"Category with Id {id} not found"));

                return Results.Ok(ApiResponse<object>.SuccessResponse(true, "Category updated successfully"));
            });

            // ✅ Delete
            app.MapDelete("/api/categories/{id}", async (IMediator mediator, int id) =>
            {
                var deleted = await mediator.Send(new DeleteCategoryCommand { Id = id });
                if (!deleted)
                    return Results.NotFound(ApiResponse<object>.FailResponse($"Category with Id {id} not found"));

                return Results.Ok(ApiResponse<object>.SuccessResponse(true, "Category deleted successfully"));
            });

            // ✅ Paged, Filter, Sort
            app.MapGet("/api/categories/paged", async (
                IMediator mediator,
                int pageNumber,
                int pageSize,
                string? search,
                string? sortBy,
                string? order) =>
            {
                var query = new GetPagedCategoriesQuery
                {
                    PageNumber = pageNumber,
                    PageSize = pageSize,
                    Search = search,
                    SortBy = sortBy,
                    Order = order
                };

                var result = await mediator.Send(query);
                return Results.Ok(ApiResponse<object>.SuccessResponse(result, "Paged categories fetched successfully"));
            });
        }
    }
}
