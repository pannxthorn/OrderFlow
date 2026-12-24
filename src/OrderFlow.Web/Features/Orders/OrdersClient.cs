using System.Net;

namespace OrderFlow.Web.Features.Orders;

public sealed record OrderSummary(Guid Id, string CustomerName, string Status, decimal Total, string? Note);

public sealed class OrdersClient(HttpClient http)
{
    public async Task<List<OrderSummary>> GetOrdersAsync(CancellationToken ct = default) =>
        await http.GetFromJsonAsync<List<OrderSummary>>("api/orders", ct) ?? [];

    // true = ยกเลิกสำเร็จ, false = ผิดกฎ (409)
    public async Task<bool> CancelOrderAsync(Guid id, CancellationToken ct = default)
    {
        var response = await http.PostAsync($"api/orders/{id}/cancel", null, ct);

        if (response.StatusCode == HttpStatusCode.Conflict)
            return false;

        response.EnsureSuccessStatusCode();
        return true;
    }
}
