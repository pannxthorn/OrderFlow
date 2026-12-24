using Microsoft.EntityFrameworkCore;
using OrderFlow.Api.Infrastructure;

namespace OrderFlow.Api.Features.Orders;

public static class AutoCancelOrder
{
    // ตั้งไว้ 1 นาทีเพื่อทดลอง ของจริงอาจเป็น TimeSpan.FromHours(24)
    public static readonly TimeSpan Delay = TimeSpan.FromMinutes(3);

    public sealed class Job(AppDbContext db, ILogger<Job> logger)
    {
        public async Task Run(Guid orderId)
        {
            var order = await db.Orders.FirstOrDefaultAsync(o => o.Id == orderId);

            if (order is null)
                return;

            if (!order.Cancel())
            {
                logger.LogInformation("ออเดอร์ของ {CustomerName} เป็น {Status} แล้ว ไม่ต้องยกเลิก",
                    order.CustomerName, order.Status);
                return;
            }

            await db.SaveChangesAsync();
            logger.LogInformation("ยกเลิกออเดอร์ของ {CustomerName} อัตโนมัติ เพราะไม่ยืนยันในเวลา",
                order.CustomerName);
        }
    }
}