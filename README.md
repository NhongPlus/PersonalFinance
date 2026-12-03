# PersonalFinanceAPI

REST API quản lý tài chính cá nhân: theo dõi ví, thu nhập và chi tiêu theo danh mục, với xác thực JWT và dữ liệu tách riêng theo từng người dùng.

> Dự án đang trong giai đoạn phát triển. Xem mục [Trạng thái và lộ trình](#trạng-thái-và-lộ-trình) để biết những gì đã hoàn thành và những gì đang làm.

## Công nghệ sử dụng

- ASP.NET Core Web API (.NET 10)
- Entity Framework Core 10 + Npgsql (PostgreSQL)
- JWT Bearer Authentication
- ASP.NET Core Identity `PasswordHasher` để băm mật khẩu
- Swagger / OpenAPI

## Cấu trúc thư mục

```
PersonalFinanceAPI/
├── Controllers/     # Nhận request, gọi service, trả response
├── Services/        # Logic nghiệp vụ
├── Interfaces/      # Khai báo interface cho service
├── DTOs/            # Đối tượng request/response
├── Models/          # Entity ánh xạ bảng trong database
├── Data/            # AppDbContext
├── Enums/           # Kiểu giao dịch (thu/chi)
└── Migrations/      # Lịch sử thay đổi schema database
```

## Yêu cầu

- [.NET SDK 10](https://dotnet.microsoft.com/download)
- PostgreSQL 14 trở lên
- (Tùy chọn) EF Core CLI: `dotnet tool install --global dotnet-ef`

## Cài đặt và chạy

1. Clone repository:

   ```bash
   git clone <url-repo>
   cd PersonalFinanceAPI
   ```

2. Cấu hình kết nối và khóa JWT. **Không** ghi thông tin nhạy cảm trực tiếp vào `appsettings.json`. Dùng User Secrets trong môi trường phát triển:

   ```bash
   dotnet user-secrets init
   dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Username=<user>;Password=<password>;Database=finance"
   dotnet user-secrets set "Jwt:Key" "<chuỗi bí mật tối thiểu 32 ký tự>"
   ```

   Các khóa cần có trong cấu hình:

   | Khóa | Ý nghĩa |
   |---|---|
   | `ConnectionStrings:DefaultConnection` | Chuỗi kết nối PostgreSQL |
   | `Jwt:Issuer` | Đơn vị phát hành token |
   | `Jwt:Audience` | Đối tượng nhận token |
   | `Jwt:Key` | Khóa ký token, tối thiểu 32 byte |

3. Tạo database theo migration:

   ```bash
   dotnet ef database update
   ```

4. Chạy ứng dụng:

   ```bash
   dotnet run
   ```

5. Mở Swagger tại `https://localhost:<port>/swagger` (chỉ bật ở môi trường Development).

## Deploy lên Railway

Dockerfile ở thư mục gốc repository build `PersonalFinanceAPI` bằng .NET 10 và lắng nghe HTTP trên cổng `8080`. Trên Railway, dùng repository root làm **Root Directory** và chọn **Dockerfile** làm builder.

Thêm các biến môi trường sau trong Railway:

| Variable | Giá trị |
|---|---|
| `ConnectionStrings__DefaultConnection` | Connection string của PostgreSQL |
| `Jwt__Issuer` | Issuer dùng để phát hành JWT |
| `Jwt__Audience` | Audience dùng để xác thực JWT |
| `Jwt__Key` | Khóa bí mật tối thiểu 32 byte |

Trong môi trường Production, API tự áp dụng EF Core migrations khi khởi động và thêm các danh mục thu/chi hệ thống còn thiếu. Giữ một replica khi dùng cách này; nếu scale nhiều replica, hãy chạy migration thành một bước riêng trước khi triển khai API.

Để tạo tài khoản demo cùng dữ liệu mẫu, đặt `DemoData__Email` và `DemoData__Password` trong Railway Variables của API. Đây là tài khoản dùng chung và có thể chỉnh sửa; chỉ dùng email/password riêng cho demo, không dùng thông tin đăng nhập cá nhân. Seeder không thay đổi tài khoản đã có dữ liệu.

## API

Các endpoint cần xác thực phải gửi header `Authorization: Bearer <token>`. Token nhận được từ `register` hoặc `login`, có hiệu lực 3 giờ.

### Xác thực — `api/Auth`

| Method | Đường dẫn | Mô tả | Xác thực |
|---|---|---|---|
| POST | `/register` | Đăng ký tài khoản, trả về token | Không |
| POST | `/login` | Đăng nhập, trả về token | Không |
| GET | `/me` | Thông tin người dùng hiện tại | Có |

Tài khoản đã đăng nhập có thể cập nhật tên bằng `PUT /api/users/profile` với `{ "fullName": "Tên mới" }`, và đổi mật khẩu bằng `PUT /api/users/password` với `{ "currentPassword": "...", "newPassword": "..." }`. Mật khẩu mới phải có ít nhất 8 ký tự.

### Ví — `api/Wallet`

| Method | Đường dẫn | Mô tả |
|---|---|---|
| GET | `/all` | Lấy danh sách ví của người dùng |
| GET | `/{id}` | Lấy một ví theo ID |
| POST | `/` | Tạo ví mới |
| PUT | `/{id}` | Cập nhật tên hoặc số dư ví |
| DELETE | `/{id}` | Xóa ví |

### Giao dịch — `api/transactions`

| Method | Đường dẫn | Mô tả |
|---|---|---|
| GET | `/` | Lấy tất cả giao dịch |
| GET | `/{id}` | Lấy một giao dịch theo ID |
| GET | `/filter` | Lọc theo tiêu đề, khoảng số tiền, loại, danh mục |
| GET | `/category/{categoryId}` | Lấy giao dịch theo danh mục |
| GET | `/monthly?month=&year=` | Lấy giao dịch theo tháng |
| POST | `/` | Tạo giao dịch |
| PUT | `/{id}` | Cập nhật giao dịch |
| DELETE | `/{id}` | Xóa giao dịch |

Ví dụ tạo giao dịch:

```json
{
  "title": "Ăn trưa",
  "amount": 50000,
  "type": 0,
  "categoryId": 2,
  "walletId": 1,
  "note": "Cơm văn phòng"
}
```

Trường `type`: `0` = Expense (chi tiêu), `1` = Income (thu nhập).

Mọi dữ liệu đều được lọc theo `UserId` lấy từ token, người dùng chỉ thấy và thao tác trên dữ liệu của chính mình.

## Mô hình dữ liệu

- **User**: tài khoản, có nhiều ví và ngân sách.
- **Wallet**: ví tiền của người dùng, có số dư. Có thể gửi và nhận `Transfer`.
- **Transaction**: một khoản thu hoặc chi, thuộc một ví và một danh mục.
- **Category**: danh mục. `UserId == null` là danh mục hệ thống, ngược lại là danh mục do người dùng tạo.
- **Budget**: hạn mức chi tiêu theo danh mục.
- **Transfer**: chuyển tiền giữa hai ví.

## Trạng thái và lộ trình

**Đã có**
- Đăng ký, đăng nhập, lấy thông tin người dùng bằng JWT
- CRUD ví, kiểm tra quyền sở hữu
- CRUD giao dịch, lọc nhiều điều kiện, lọc theo tháng và theo danh mục
- Cập nhật số dư ví khi thêm, sửa, xóa giao dịch (hoàn tác ảnh hưởng cũ khi sửa hoặc xóa)
- Chuyển tiền giữa ví cùng người dùng trong một transaction
- CRUD ngân sách và theo dõi phần trăm, số dư còn lại và trạng thái vượt hạn mức
- Dashboard thu nhập, chi tiêu, theo danh mục và tổng số dư ví
- Phân trang, sắp xếp và lọc giao dịch
- Giao dịch định kỳ với xử lý các khoản đến hạn
- Mục tiêu tiết kiệm và theo dõi tiến độ đóng góp
- Xuất giao dịch theo tháng ra CSV
- Thông báo vượt ngân sách và trạng thái đã đọc
- Xử lý lỗi toàn cục: lỗi nghiệp vụ trả 400, lỗi xác thực trả 401, lỗi hệ thống trả 500

**Đang phát triển**
- Chu kỳ xử lý giao dịch định kỳ tự động theo lịch nền
- Gửi notification qua push/email thay vì API thông báo nội bộ

**Đã biết, chưa xử lý**
- `PUT /api/Wallet/{id}` vẫn cho sửa số dư trực tiếp, có thể lệch với lịch sử giao dịch. Cần quyết định cách xử lý.

**Dự kiến**
- Giao dịch định kỳ
- Mục tiêu tiết kiệm
- Phân trang và xuất CSV
- Unit test và integration test

### Tính năng mở rộng

| Tính năng | Độ ưu tiên | Độ khó |
|---|---|---|
| Tự động cập nhật số dư Wallet | Rất cao | Trung bình |
| Transfer giữa các Wallet | Rất cao | Trung bình - Cao |
| Budget và cảnh báo vượt hạn mức | Rất cao | Trung bình |
| Dashboard thống kê tài chính | Cao | Trung bình |
| Phân trang, sắp xếp, lọc nâng cao | Cao | Trung bình |
| Giao dịch định kỳ | Cao | Cao |
| Mục tiêu tiết kiệm | Trung bình | Trung bình |
| Xuất báo cáo Excel/CSV | Trung bình | Trung bình |
| Notification | Trung bình | Cao |

## Ghi chú

- Dự án được xây dựng nhằm mục đích học tập và làm portfolio.
