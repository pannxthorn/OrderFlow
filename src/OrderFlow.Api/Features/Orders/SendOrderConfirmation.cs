using Hangfire;
using Microsoft.EntityFrameworkCore;
using OrderFlow.Api.Infrastructure;

namespace OrderFlow.Api.Features.Orders;

public static class SendOrderConfirmation
{
    public sealed class Job(AppDbContext db, ILogger<Job> logger)
    {
        [Queue("emails")]
        [AutomaticRetry(Attempts = 3, DelaysInSeconds = [5, 5, 5])]
        public async Task Run(Guid orderId)
        {
            var order = await db.Orders.Include(o => o.Items)
                                       .FirstOrDefaultAsync(o => o.Id == orderId);

            if (order is null)
            {
                logger.LogWarning("ไม่พบออเดอร์ {OrderId} จึงไม่ส่งอีเมล", orderId);
                return;
            }

            if (order.ConfirmationSentAt is null)
            {
                // จำลองการส่งอีเมลที่ใช้เวลา 3 วินาที
                await Task.Delay(TimeSpan.FromSeconds(3));

                logger.LogInformation("ส่งอีเมลยืนยันให้ {CustomerName} แล้ว ยอดรวม {Total:N2} บาท",
                    order.CustomerName, order.Total);

                order.MarkConfirmationSent();
                await db.SaveChangesAsync();
            }
            else
            {
                logger.LogInformation("เคยส่งอีเมลให้ {CustomerName} แล้ว ข้ามไป", order.CustomerName);
            }

        }
    }
}