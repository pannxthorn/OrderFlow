using Hangfire;
using OrderFlow.Api.Common;

namespace OrderFlow.Api.Features.Demo;

public static class HelloJob
{
    public sealed class Job(ILogger<Job> logger)
    {
        [Queue("slow")]
        public async Task Run(string name)
        {
            logger.LogInformation("เริ่มงานของ {Name}", name);

            await Task.Delay(TimeSpan.FromSeconds(5));

            logger.LogInformation("งานของ {Name} เสร็จแล้ว", name);
        }
    }

    public sealed class Endpoint : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app) =>
            app.MapPost("/api/demo/hello", (string name, int count, IBackgroundJobClient jobs) =>
            {
                for (var i = 1; i <= count; i++)
                {
                    var jobName = $"{name} {i}";
                    jobs.Enqueue<Job>(job => job.Run(jobName));
                }

                return Results.Accepted();
            })
                .WithTags("Demo");
    }
}