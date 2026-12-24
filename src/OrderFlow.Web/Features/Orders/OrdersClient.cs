using System.Net;
using Microsoft.AspNetCore.Http;

namespace OrderFlow.Web.Features.Orders;

public sealed record OrderSummary(Guid Id, string CustomerName, string Status, decimal Total, string? Note);

public sealed record NewOrder(string CustomerName, List<NewOrderItem> Items, string? Note);
public sealed record NewOrderItem(string ProductName, int Quantity, decimal UnitPrice);

public sealed class OrdersClient(HttpClient http)
{
    public async Task<List<OrderSummary>> GetOrdersAsync(CancellationToken ct = default) =>
        await http.GetFromJsonAsync<List<OrderSummary>>("api/orders", ct) ?? [];

    // คืนข้อความ error แยกตามช่อง เช่น "Items[0].Quantity" ถ้าว่างแปลว่าสร้างสำเร็จ
    public async Task<IDictionary<string, string[]>> CreateOrderAsync(NewOrder order, CancellationToken ct = default)
    {
        var response = await http.PostAsJsonAsync("api/orders", order, ct);

        if (response.StatusCode == HttpStatusCode.BadRequest)
        {
            var problem = await response.Content.ReadFromJsonAsync<HttpValidationProblemDetails>(ct);

            if (problem?.Errors.Count > 0)
                return problem.Errors;
        }

        response.EnsureSuccessStatusCode();
        return new Dictionary<string, string[]>();
    }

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
