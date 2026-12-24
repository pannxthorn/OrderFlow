using Microsoft.EntityFrameworkCore;
using OrderFlow.Api.Common;
using OrderFlow.Api.Infrastructure;

namespace OrderFlow.Api.Features.Orders;

public static class GetOrderById
{
    public sealed record Query(Guid Id);

    public sealed record Response(
        Guid Id, string CustomerName, string Status, decimal Total, string? Note, List<ItemResponse> Items);

    public sealed record ItemResponse(string ProductName, int Quantity, decimal UnitPrice);

    public sealed class Handler(AppDbContext db) : IQueryHandler<Query, Response?>
    {
        public async Task<Response?> Handle(Query query, CancellationToken ct)
        {
            var order = await db.Orders.AsNoTracking()
                                       .Include(o => o.Items)
                                       .FirstOrDefaultAsync(o => o.Id == query.Id, ct);

            if (order is null)
                return null;

            return new Response(
                order.Id,
                order.CustomerName,
                order.Status.ToString(),
                order.Total,
                order.Note,
                order.Items.Select(i => new ItemResponse(
                    i.ProductName,
                    i.Quantity,
                    i.UnitPrice
                )).ToList());
        }
    }

    public sealed class Endpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app) =>
            app.MapGet("/api/orders/{id:guid}", async (
                    Guid id,
                    IQueryHandler<Query, Response?> handler,
                    CancellationToken ct) =>
            {
                var order = await handler.Handle(new Query(id), ct);

                return order is null ? Results.NotFound() : Results.Ok(order);
            })
                .WithTags("Orders");
    }
}