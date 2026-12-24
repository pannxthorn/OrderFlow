using OrderFlow.Api.Features.Reports;
using FluentValidation;
using Hangfire;
using Microsoft.EntityFrameworkCore;
using OrderFlow.Api.Common;
using OrderFlow.Api.Infrastructure;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);
var assembly = typeof(Program).Assembly;

builder.Services.AddOpenApi();
builder.Services.AddDbContext<AppDbContext>(o =>
    o.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

// Client + Storage: จดงานลง SQL Server ตัวเดียวกับออเดอร์
builder.Services.AddHangfire(c => c
    .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
    .UseSimpleAssemblyNameTypeSerializer()
    .UseRecommendedSerializerSettings()
    .UseSqlServerStorage(builder.Configuration.GetConnectionString("Default")));

// Server: ตัวที่หยิบงานไปทำ แยก worker 2 กลุ่ม งานช้าจะได้ไม่ขวางงานด่วน
builder.Services.AddHangfireServer(o =>
{
    o.ServerName = "fast";
    o.Queues = ["emails", "default"];
    o.WorkerCount = 5;
});
builder.Services.AddHangfireServer(o =>
{
    o.ServerName = "slow";
    o.Queues = ["slow"];
    o.WorkerCount = 2;
});

builder.Services.AddHandlers(assembly);
builder.Services.AddEndpoints(assembly);
builder.Services.AddValidatorsFromAssembly(assembly);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
    app.MapHangfireDashboard();
}

app.UseHttpsRedirection();

app.MapEndpoints();

// ทุกวัน ตี 1 เวลาไทย
app.Services.GetRequiredService<IRecurringJobManager>().AddOrUpdate<DailySalesReport.Job>(
    "daily-sales-report",
    job => job.RunForYesterday(),
    "0 1 * * *",
    new RecurringJobOptions { TimeZone = DailySalesReport.ThaiTime });


app.Run();