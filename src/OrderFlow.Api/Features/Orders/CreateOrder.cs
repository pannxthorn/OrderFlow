using FluentValidation;
using Hangfire;
using OrderFlow.Api.Common;
using OrderFlow.Api.Domain;
using OrderFlow.Api.Infrastructure;

namespace OrderFlow.Api.Features.Orders;

public static class CreateOrder
{
    public sealed record Command(string CustomerName, List<Item> Items, string? Note = null);
    public sealed record Item(string ProductName, int Quantity, decimal UnitPrice);

    public sealed record Response(Guid Id);

    public sealed class Validator : AbstractValidator<Command>
    {
        public Validator()
        {
            RuleFor(x => x.CustomerName).NotEmpty().WithMessage("กรุณาระบุชื่อลูกค้า")
                .MaximumLength(200).WithMessage("ชื่อลูกค้ายาวได้ไม่เกิน 200 ตัวอักษร");

            RuleFor(x => x.Note).MaximumLength(500).WithMessage("หมายเหตุยาวได้ไม่เกิน 500 ตัวอักษร");

            RuleFor(x => x.Items).NotEmpty().WithMessage("ต้องมีสินค้าอย่างน้อย 1 รายการ");

            RuleForEach(x => x.Items).ChildRules(item =>
            {
                item.RuleFor(i => i.ProductName)
                    .NotEmpty().WithMessage("กรุณาระบุชื่อสินค้า")
                    .MaximumLength(200).WithMessage("ชื่อสินค้ายาวได้ไม่เกิน 200 ตัวอักษร");

                item.RuleFor(i => i.Quantity)
                    .GreaterThan(0).WithMessage("จำนวนต้องมากกว่า 0");

                item.RuleFor(i => i.UnitPrice)
                    .GreaterThanOrEqualTo(0).WithMessage("ราคาต้องไม่ติดลบ");
            });
        }
    }

    public sealed class Handler(AppDbContext db, IBackgroundJobClient jobs) : ICommandHandler<Command, Response>
    {
        public async Task<Response> Handle(Command command, CancellationToken ct)
        {
            var order = Order.Create(command.CustomerName,
                                     command.Items.Select(i => new OrderItem(i.ProductName, i.Quantity, i.UnitPrice)),
                                     command.Note);

            db.Orders.Add(order);
            await db.SaveChangesAsync(ct);

            jobs.Enqueue<SendOrderConfirmation.Job>(job => job.Run(order.Id));
            jobs.Schedule<AutoCancelOrder.Job>(job => job.Run(order.Id), AutoCancelOrder.Delay);

            return new Response(order.Id);
        }
    }

    public sealed class Endpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app) =>
            app.MapPost("/api/orders", async (
                    Command command,
                    ICommandHandler<Command, Response> handler,
                    CancellationToken ct) =>
            {
                var response = await handler.Handle(command, ct);
                return Results.Created($"/api/orders/{response.Id}", response);
            }).WithValidation<Command>().WithTags("Orders");
    }
}