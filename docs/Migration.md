# วิธีใช้ EF Core Migration ใน OrderFlow

## Migration คืออะไร

Migration คือไฟล์ C# ที่บันทึกว่า **ตารางในฐานข้อมูลต้องเปลี่ยนอย่างไร** EF Core สร้างให้โดยเทียบ class ของเรากับ migration ล่าสุด

```
แก้ Order.cs  ──Add-Migration──►  ไฟล์ใน Migrations/  ──Update-Database──►  ตารางใน SQL Server
```

- `Add-Migration` แค่สร้างไฟล์ **ยังไม่แตะฐานข้อมูล**
- `Update-Database` คือตอนที่ฐานข้อมูลเปลี่ยนจริง

---

## เตรียมก่อนใช้ครั้งแรก

- [ ] ลง package `Microsoft.EntityFrameworkCore.SqlServer` และ `Microsoft.EntityFrameworkCore.Tools` เวอร์ชัน 10.0.16
- [ ] มี `ConnectionStrings:Default` ใน `appsettings.json`
- [ ] มี `AddDbContext<AppDbContext>(...)` ใน `Program.cs`
- [ ] หยุดโปรแกรม (**Shift+F5**) แล้ว build ผ่าน (**Ctrl+Shift+B**)

### เปิดหน้าต่างสำหรับพิมพ์คำสั่ง

1. **Tools → NuGet Package Manager → Package Manager Console**
2. ช่อง **Default project** เลือก **OrderFlow.Api**

คำสั่งทั้งหมดในไฟล์นี้พิมพ์ในหน้าต่างนี้ ไม่ใช่ terminal ปกติ

---

## ครั้งแรก: สร้างฐานข้อมูล

```text
Add-Migration InitialCreate
```

จะได้โฟลเดอร์ `Migrations` ที่มี 3 ไฟล์:

| ไฟล์ | หน้าที่ |
|---|---|
| `<วันเวลา>_InitialCreate.cs` | สิ่งที่จะเปลี่ยน เปิดอ่านตรวจได้ |
| `<วันเวลา>_InitialCreate.Designer.cs` | ข้อมูลภายในของ EF Core ไม่ต้องแก้ |
| `AppDbContextModelSnapshot.cs` | ภาพรวมตารางล่าสุด ไม่ต้องแก้ |

จากนั้นสั่งให้ฐานข้อมูลเปลี่ยนจริง:

```text
Update-Database
```

จะได้ฐานข้อมูล `OrderFlow` ที่มีตาราง `Orders`, `OrderItem` และ `__EFMigrationsHistory` (ตารางที่ EF Core ใช้จำว่ารัน migration ไหนไปแล้ว)

---

## ครั้งต่อไป: เมื่อแก้ class

ตัวอย่าง: เพิ่มช่องหมายเหตุให้ออเดอร์

**1. แก้ `Domain/Order.cs`**

```csharp
public string? Note { get; private set; }
```

ใส่ `?` เพื่อให้ว่างได้ เพราะออเดอร์เก่าในตารางยังไม่มีค่านี้

**2. สร้าง migration** ตั้งชื่อให้บอกว่าทำอะไร

```text
Add-Migration AddOrderNote
```

**3. เปิดไฟล์ที่ได้มาตรวจ**

- `Up()` คือสิ่งที่จะทำ ควรเห็นแค่ `AddColumn` ของ `Note`
- `Down()` คือวิธีย้อนกลับ

**4. อัปเดตฐานข้อมูล**

```text
Update-Database
```

> ⚠️ ถ้าใน `Up()` มี `DropColumn` หรือ `DropTable` แปลว่า **ข้อมูลส่วนนั้นจะหาย** ให้หยุดตรวจก่อนเสมอ
> โดยเฉพาะตอนเปลี่ยนชื่อ property ควรเห็น `RenameColumn` ถ้าเห็นเป็น `DropColumn` คู่กับ `AddColumn` ต้องแก้ไฟล์เองก่อนรัน

---

## ย้อนกลับ

**ยังไม่ได้รัน `Update-Database`** ลบ migration ล่าสุดได้เลย:

```text
Remove-Migration
```

**รัน `Update-Database` ไปแล้ว** ให้ย้อนฐานข้อมูลไปตัวก่อนหน้า แล้วค่อยลบไฟล์:

```text
Update-Database InitialCreate
```
```text
Remove-Migration
```

> ⚠️ ข้อมูลในคอลัมน์หรือตารางที่ถูกย้อนจะหายไปด้วย ในตัวอย่างนี้คือข้อความใน `Note` ทั้งหมด

---

## สรุปคำสั่ง

| คำสั่ง | ทำอะไร | แตะฐานข้อมูล |
|---|---|---|
| `Add-Migration <ชื่อ>` | สร้างไฟล์ migration | ไม่ |
| `Update-Database` | รัน migration ที่ยังไม่ได้รัน | ใช่ |
| `Update-Database <ชื่อ>` | ไปยัง migration ที่ระบุ | ใช่ |
| `Remove-Migration` | ลบไฟล์ migration ล่าสุด | ไม่ |
| `Get-Migration` | ดูรายการทั้งหมด | อ่านอย่างเดียว |
| `Script-Migration -Idempotent` | สร้างไฟล์ SQL ไปรันบน server จริง | ไม่ |

---

## ปัญหาที่พบบ่อย

| ข้อความ | สาเหตุและวิธีแก้ |
|---|---|
| `Add-Migration is not recognized` | ยังไม่ได้ลง `EntityFrameworkCore.Tools` หรือพิมพ์ผิดหน้าต่าง ต้องเป็น Package Manager Console |
| `Build failed` | โค้ดมี error หรือโปรแกรมยังรันอยู่ กด Shift+F5 แล้ว build ให้ผ่านก่อน |
| `No DbContext was found` | เลือก Default project ผิด ต้องเป็น OrderFlow.Api |
| `The model ... has pending changes` | แก้ class แล้วยังไม่ได้ทำ `Add-Migration` |
| `A network-related or instance-specific error` | SQL Server ไม่ได้รัน เปิด `services.msc` แล้ว Start ตัว **SQL Server (SQLEXPRESS)** หรือตรวจชื่อ server ใน `appsettings.json` |
| `Invalid object name 'Orders'` | ยังไม่ได้รัน `Update-Database` |

---

## กฎที่ควรจำ

1. แก้ตารางผ่าน class และ migration เท่านั้น อย่าไปแก้ใน SQL Server ตรงๆ
2. เปิดอ่านไฟล์ migration ทุกครั้งก่อน `Update-Database`
3. หนึ่ง migration ต่อหนึ่งเรื่อง และตั้งชื่อให้อ่านรู้เรื่อง
4. อย่าแก้หรือลบ migration ที่ใช้กับ server จริงหรือแชร์ให้คนอื่นแล้ว ให้สร้างตัวใหม่แทน
5. เก็บโฟลเดอร์ `Migrations` ไว้ใน Git ด้วย
6. สำรองข้อมูลก่อนรันกับฐานข้อมูลจริงทุกครั้ง
