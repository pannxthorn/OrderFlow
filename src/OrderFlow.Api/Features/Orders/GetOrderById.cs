using Microsoft.EntityFrameworkCore;
using OrderFlow.Api.Common;
using OrderFlow.Api.Infrastructure;

namespace OrderFlow.Api.Features.Orders;

public static class GetOrderById
{
    // 1) ต้องรู้อะไรถึงจะหาออเดอร์เจอ
    public sealed record Query(Guid Id);

    public sealed record Response(
        Guid Id, string CustomerName, string Status, decimal Total, string? Note, List<ItemResponse> Items);

    public sealed record ItemResponse(string ProductName, int Quantity, decimal UnitPrice);

    // 2) เป็น Command หรือ Query
    public sealed class Handler(AppDbContext db) : IQueryHandler<Query, Response?>
    {
        public async Task<Response?> Handle(Query query, CancellationToken ct)
        {
            var order = await db.Orders.AsNoTracking()
                                       .Include(o => o.Items)
                                       .FirstOrDefaultAsync(o => o.Id == query.Id, ct);   // 3) เงื่อนไขการหา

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
                )).ToList());   // 4) แปลงเป็น ItemResponse
        }
    }

    public sealed class Endpoint : IEndpoint   // 5) ถ้าลืมตัวนี้จะได้ 404 ทุกครั้ง
    {
        public void MapEndpoint(IEndpointRouteBuilder app) =>
            app.MapGet("/api/orders/{id:guid}", async (
                    Guid id,
                    IQueryHandler<Query, Response?> handler,
                    CancellationToken ct) =>
            {
                var order = await handler.Handle(new Query(id), ct);

                return order is null ? Results.NotFound() : Results.Ok(order);   // 6) ไม่เจอคืนอะไร เจอคืนอะไร
            })
                .WithTags("Orders");
    }
}