# OrderFlow

ระบบจัดการออเดอร์ สร้างขึ้นเพื่อเรียนรู้การทำงานเบื้องหลังด้วย [Hangfire](https://www.hangfire.io) บน .NET 10

## ทำอะไรได้บ้าง

- สร้าง ดู ยืนยัน และยกเลิกออเดอร์
- หน้าเว็บแสดงภาพรวม รายการออเดอร์ และฟอร์มสร้างออเดอร์
- งานเบื้องหลัง 3 งาน

| งาน | ทำงานเมื่อไร | คิว |
|---|---|---|
| ส่งอีเมลยืนยัน (จำลองด้วย log) | ทันทีหลังสร้างออเดอร์ | `emails` |
| ยกเลิกออเดอร์ที่ยังไม่ยืนยัน | 3 นาทีหลังสร้าง (ค่าสำหรับทดลอง) | `default` |
| สรุปยอดขายของเมื่อวาน (แสดงใน log) | ทุกวัน 01:00 เวลาไทย | `slow` |

## เทคโนโลยี

| ส่วน | ใช้ |
|---|---|
| Backend | ASP.NET Core Minimal API, Vertical Slice + CQRS |
| Frontend | Blazor (Interactive Server), MudBlazor |
| ฐานข้อมูล | SQL Server, EF Core |
| งานเบื้องหลัง | Hangfire |
| อื่น ๆ | FluentValidation, Scalar |

## เริ่มใช้งาน

ต้องมี [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) และ SQL Server (ค่าเริ่มต้นใช้ `localhost\SQLEXPRESS`)

**1. โหลดโปรเจค**

```powershell
git clone https://github.com/pannxthorn/OrderFlow.git
cd OrderFlow
```

ถ้าใช้ SQL Server ตัวอื่น แก้ `ConnectionStrings:Default` ใน `src/OrderFlow.Api/appsettings.json`

**2. สร้างฐานข้อมูล** ต้องทำก่อนรัน API ครั้งแรก

```powershell
dotnet restore
dotnet tool install --global dotnet-ef
dotnet ef database update --project src/OrderFlow.Api
```

ตารางของ Hangfire จะถูกสร้างเองตอนรัน API ครั้งแรก

**3. รัน API และเว็บ** คนละหน้าต่าง

```powershell
dotnet run --project src/OrderFlow.Api --launch-profile https
```

```powershell
dotnet run --project src/OrderFlow.Web --launch-profile https
```

ถ้าเบราว์เซอร์ไม่เชื่อถือใบรับรอง ให้รัน `dotnet dev-certs https --trust` หนึ่งครั้ง

ใน Visual Studio ตั้ง Multiple startup projects ให้รันทั้ง `OrderFlow.Api` และ `OrderFlow.Web`

| หน้า | ที่อยู่ |
|---|---|
| เว็บ | https://localhost:7116 |
| เอกสาร API (Scalar) | https://localhost:7026/scalar |
| Hangfire Dashboard | https://localhost:7026/hangfire |

Scalar และ Dashboard เปิดเฉพาะตอนรันแบบ Development

## API

| Method | Path | ใช้ทำอะไร |
|---|---|---|
| `GET` | `/api/orders` | ดูออเดอร์ทั้งหมด |
| `GET` | `/api/orders/{id}` | ดูออเดอร์เดียวพร้อมสินค้า |
| `POST` | `/api/orders` | สร้างออเดอร์ |
| `POST` | `/api/orders/{id}/confirm` | ยืนยันออเดอร์ |
| `POST` | `/api/orders/{id}/cancel` | ยกเลิกออเดอร์ |
| `POST` | `/api/reports/daily-sales?date=2026-12-24` | สั่งสรุปยอดของวันที่ระบุ |
| `POST` | `/api/demo/hello?name=slow&count=10` | ส่งงานช้าไปทดลองคิว |

หน้าเว็บยังไม่มีปุ่มยืนยัน ให้ยืนยันผ่าน Scalar

## โครงสร้าง

```
src/
├─ OrderFlow.Api/
│  ├─ Common/           CQRS, endpoint และ validation ที่ใช้ร่วมกัน
│  ├─ Domain/           Order และกติกาของออเดอร์
│  ├─ Features/         1 ฟีเจอร์ = 1 ไฟล์
│  │  ├─ Orders/
│  │  ├─ Reports/
│  │  └─ Demo/
│  ├─ Infrastructure/   AppDbContext
│  └─ Migrations/
└─ OrderFlow.Web/
   ├─ Components/       layout, theme และหน้าแรก
   └─ Features/Orders/  รายการและฟอร์มออเดอร์
docs/
└─ Migration.md         วิธีทำ migration
```

## สิ่งที่ยังไม่มี

- ระบบล็อกอิน และสิทธิ์เข้า Hangfire Dashboard
- การส่งอีเมลจริง
- ชุดทดสอบอัตโนมัติ
