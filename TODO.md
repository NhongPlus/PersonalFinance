# TODO — PersonalFinanceAPI

Danh sách đầu việc, sắp xếp theo thứ tự ưu tiên từ trên xuống.

## Ưu tiên 1: Kiểm chứng những gì đã sửa

- [ ] Đặt User Secrets (`ConnectionStrings:DefaultConnection`, `Jwt:Key`)
- [ ] Chạy `dotnet ef database update`
- [ ] Thử luồng end-to-end: đăng ký → tạo ví → thêm thu/chi → kiểm tra số dư → sửa → xóa → kiểm tra lại số dư
- [ ] Thử endpoint theo tháng (`GET /api/transactions/monthly`)
- [ ] Thử các trường hợp lỗi: ví của người khác, danh mục không hợp lệ, sai mật khẩu (mong đợi 400/401)

## Ưu tiên 2: Quyết định cần bạn chọn

- [ ] Xử lý `PUT /api/Wallet/{id}` đang cho sửa `Balance` trực tiếp:
  - [ ] Phương án A: bỏ quyền sửa số dư, chỉ cho đổi tên ví
  - [ ] Phương án B: giữ quyền sửa, nhưng tự tạo giao dịch "điều chỉnh số dư"

## Ưu tiên 3: Tính năng còn thiếu

- [ ] **Chuyển tiền giữa các ví (Transfer)**
  - [ ] Service: trừ ví nguồn, cộng ví đích trong một lần `SaveChanges`
  - [ ] Chặn chuyển cho chính ví đó, chặn số tiền ≤ 0
  - [ ] Quyết định có ghi chuyển tiền vào lịch sử giao dịch hay không
  - [ ] Endpoint `POST /api/transfers`
- [ ] **Danh mục (Category)**
  - [ ] Viết CRUD trong `CategoryController`
  - [ ] Không cho sửa hoặc xóa danh mục hệ thống (`UserId == null`)
  - [ ] Không cho xóa danh mục đang có giao dịch
- [ ] **Ngân sách (Budget)**
  - [ ] Endpoint đặt hạn mức theo danh mục và tháng
  - [ ] Trả về: đã chi, còn lại, phần trăm đã dùng, có vượt hay chưa
- [ ] **Dashboard / báo cáo**
  - [ ] Tổng thu, tổng chi, số dư theo tháng
  - [ ] Chi tiêu theo danh mục (dùng cho biểu đồ tròn)

## Ưu tiên 4: Dọn dẹp và chất lượng

- [ ] Xử lý `UserController` đang rỗng (xóa file hoặc thêm endpoint đổi tên, đổi mật khẩu)
- [ ] Validation (`[Required]`, `[Range]`, `[StringLength]`) cho mọi DTO, không chỉ danh mục
- [ ] Phân trang và sắp xếp cho danh sách giao dịch
- [ ] Viết integration test với `WebApplicationFactory` cho luồng số dư

## Ưu tiên 5: Đưa lên GitHub và hoàn thiện hồ sơ

- [ ] `git init`, kiểm tra không còn secret trong file nào
- [ ] Commit và push lên GitHub
- [ ] Cập nhật README: đánh dấu các mục đã xong, thêm ảnh chụp Swagger
- [ ] Thêm Docker Compose để chạy API và PostgreSQL bằng một lệnh (tùy chọn)
- [ ] Deploy để có link demo cho CV (tùy chọn)
