namespace OrderFlow.Web.Features.Orders;

// ชื่อไทยและสีของแต่ละสถานะ ใช้ร่วมกันทั้งหน้าภาพรวมและหน้าออเดอร์
public sealed record OrderStatusInfo(string Key, string Label, string Color)
{
    public static readonly OrderStatusInfo[] All =
    [
        new("Pending", "รอยืนยัน", "#6F6BE8"),
        new("Confirmed", "ยืนยันแล้ว", "#2BA8C9"),
        new("Shipped", "จัดส่งแล้ว", "#1F7A3A"),
        new("Cancelled", "ยกเลิกแล้ว", "#A3AAB8")
    ];

    // สถานะที่ไม่รู้จัก แสดงชื่อเดิมจาก API
    public static OrderStatusInfo Of(string key) =>
        All.FirstOrDefault(s => s.Key == key) ?? new(key, key, "#A3AAB8");
}