using Hangfire;
using Microsoft.EntityFrameworkCore;
using OrderFlow.Api.Common;
using OrderFlow.Api.Domain;
using OrderFlow.Api.Infrastructure;

namespace OrderFlow.Api.Features.Reports;

public static class DailySalesReport
{
    public static readonly TimeZoneInfo ThaiTime = TimeZoneInfo.FindSystemTimeZoneById("Asia/Bangkok");

    public sealed class Job(AppDbContext db, ILogger<Job> logger)
    {
        // cron เรียกตัวนี้: หาว่า "เมื่อวาน" คือวันไหน ณ ตอนที่งานรัน
        [Queue("slow")]
        public Task RunForYesterday()
        {
            var today = DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, ThaiTime));

            return Run(today.AddDays(-1));
        }

        [Queue("slow")]
        public async Task Run(DateOnly date)
        {
            // เที่ยงคืนเวลาไทย แปลงเป็น UTC ให้ตรงกับที่เก็บในฐานข้อมูล
            var start = TimeZoneInfo.ConvertTimeToUtc(date.ToDateTime(TimeOnly.MinValue), ThaiTime);
            var end = start.AddDays(1);

            var orders = await db.Orders.AsNoTracking()
                                        .Include(o => o.Items)
                                        .Where(o => o.CreatedAt >= start && o.CreatedAt < end)
                                        .ToListAsync();

            var sold = orders.Where(o => o.Status != OrderStatus.Cancelled).ToList();

            logger.LogInformation(
                "สรุปวันที่ {Date:yyyy-MM-dd}: {Count} ออเดอร์ ยกเลิก {Cancelled} ยอดขาย {Total:N2} บาท",
                date, orders.Count, orders.Count - sold.Count, sold.Sum(o => o.Total));
        }
    }

    // สั่งสรุปวันไหนก็ได้ย้อนหลัง
    public sealed class Endpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app) =>
            app.MapPost("/api/reports/daily-sales", (DateOnly date, IBackgroundJobClient jobs) =>
            {
                var jobId = jobs.Enqueue<Job>(job => job.Run(date));

                return Results.Accepted(value: new { jobId });
            })
                .WithTags("Reports");
    }
}