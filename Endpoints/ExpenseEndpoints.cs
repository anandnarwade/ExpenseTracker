using ExpenseTracker.Application.Features.Expenses.Commands;
using ExpenseTracker.Application.Features.Expenses.Queries;
using ExpenseTracker.API;
using MediatR;

namespace ExpenseTracker.API.Endpoints
{
    public static class ExpenseEndpoints
    {
        public static void MapExpenseEndpoints(this IEndpointRouteBuilder app)
        {
            // ✅ Get All Expenses
            app.MapGet("/api/expenses", async (IMediator mediator) =>
            {
                var result = await mediator.Send(new GetAllExpensesQuery());
                return Results.Ok(ApiResponse<object>.SuccessResponse(result, "Expenses fetched successfully"));
            });

            // ✅ Get Expense by Id
            app.MapGet("/api/expenses/{id}", async (IMediator mediator, int id) =>
            {
                var result = await mediator.Send(new GetExpenseByIdQuery { Id = id });
                if (result == null)
                    return Results.NotFound(ApiResponse<object>.FailResponse($"Expense with Id {id} not found"));

                return Results.Ok(ApiResponse<object>.SuccessResponse(result, "Expense fetched successfully"));
            });

            // ✅ Create Expense (Validation handled by FluentValidation)
            app.MapPost("/api/expenses", async (IMediator mediator, CreateExpenseCommand command) =>
            {
                var id = await mediator.Send(command);
                return Results.Ok(ApiResponse<int>.SuccessResponse(id, "Expense created successfully"));
            });

            // ✅ Update Expense
            app.MapPut("/api/expenses/{id}", async (IMediator mediator, int id, UpdateExpenseCommand command) =>
            {
                if (id != command.Id)
                    return Results.BadRequest(ApiResponse<object>.FailResponse("Id mismatch in request"));

                var updated = await mediator.Send(command);
                if (!updated)
                    return Results.NotFound(ApiResponse<object>.FailResponse($"Expense with Id {id} not found"));

                return Results.Ok(ApiResponse<object>.SuccessResponse(true, "Expense updated successfully"));
            });

            // ✅ Delete Expense
            app.MapDelete("/api/expenses/{id}", async (IMediator mediator, int id) =>
            {
                var deleted = await mediator.Send(new DeleteExpenseCommand { Id = id });
                if (!deleted)
                    return Results.NotFound(ApiResponse<object>.FailResponse($"Expense with Id {id} not found"));

                return Results.Ok(ApiResponse<object>.SuccessResponse(true, "Expense deleted successfully"));
            });

            // ✅ Paged, Filtered, and Sorted Expenses
            app.MapGet("/api/expenses/paged", async (
                IMediator mediator,
                int pageNumber,
                int pageSize,
                int? categoryId,
                decimal? minAmount,
                decimal? maxAmount,
                DateTime? fromDate,
                DateTime? toDate,
                string? sortBy,
                string? order) =>
            {
                var query = new GetPagedExpensesQuery
                {
                    PageNumber = pageNumber,
                    PageSize = pageSize,
                    CategoryId = categoryId,
                    MinAmount = minAmount,
                    MaxAmount = maxAmount,
                    FromDate = fromDate,
                    ToDate = toDate,
                    SortBy = sortBy,
                    Order = order
                };

                var result = await mediator.Send(query);
                return Results.Ok(ApiResponse<object>.SuccessResponse(result, "Paged expenses fetched successfully"));
            });
        }
    }
}
