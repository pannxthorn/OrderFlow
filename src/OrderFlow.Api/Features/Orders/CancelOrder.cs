using Microsoft.EntityFrameworkCore;
using OrderFlow.Api.Common;
using OrderFlow.Api.Infrastructure;

namespace OrderFlow.Api.Features.Orders;

public static class CancelOrder
{
    public sealed record Command(Guid Id);

    public enum Result { Success, NotFound, NotAllowed }

    public sealed class Handler(AppDbContext db) : ICommandHandler<Command, Result>
    {
        public async Task<Result> Handle(Command command, CancellationToken ct)
        {
            var order = await db.Orders.AsNoTracking().FirstOrDefaultAsync(o => o.Id == command.Id, ct);

            if (order is null)
                return Result.NotFound;

            if (!order.Cancel())
                return Result.NotAllowed;

            db.Orders.Update(order);
            return Result.Success;
        }
    }

    public sealed class Endpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app) =>
            app.MapPost("/api/orders/{id:guid}/cancel", async (
                    Guid id,
                    ICommandHandler<Command, Result> handler,
                    CancellationToken ct) =>
            {
                var result = await handler.Handle(new Command(id), ct);

                return result switch
                {
                    Result.Success => Results.NoContent(),
                    Result.NotFound => Results.NotFound(),   // 8)
                    _ => Results.Conflict(new { message = "ออเดอร์นี้ยกเลิกไม่ได้" })
                };
            })
                .WithTags("Orders");
    }
}