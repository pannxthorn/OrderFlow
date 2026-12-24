using Microsoft.EntityFrameworkCore;
using OrderFlow.Api.Common;
using OrderFlow.Api.Infrastructure;

namespace OrderFlow.Api.Features.Orders;

public static class GetOrders
{
    public sealed record Query;

    public sealed record Response(Guid Id, string CustomerName, string Status, decimal Total, string? Note = null);

    public sealed class Handler(AppDbContext db) : IQueryHandler<Query, List<Response>>
    {
        public async Task<List<Response>> Handle(Query query, CancellationToken ct)
        {
            var orders = await db.Orders.AsNoTracking()
                                        .Include(o => o.Items)
                                        .ToListAsync(ct);

            return orders.Select(o => new Response(o.Id, o.CustomerName, o.Status.ToString(), o.Total, o.Note)).ToList();
        }
    }

    public sealed class Endpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app) =>
            app.MapGet("/api/orders", async (
                    IQueryHandler<Query, List<Response>> handler,
                    CancellationToken ct) =>
                    Results.Ok(await handler.Handle(new Query(), ct)))
                .WithTags("Orders");
    }
}