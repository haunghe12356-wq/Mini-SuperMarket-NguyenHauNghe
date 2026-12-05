# Mini-SuperMarket-NguyenHauNghe

Bài thực hành Buổi 1 + Buổi 2 - Lập trình Ứng dụng .NET Core: **Hệ thống quản lý siêu thị mini** (Backend Web API + WinForms Client).

- **Buổi 1:** CRUD Nhóm hàng (Categories) và Khách hàng (Customers).
- **Buổi 2:** Bảo mật & phân quyền **JWT** cho Web API, Data Annotations cho Customer, màn hình đăng nhập `FormLogin` + `SessionManager` trên WinForms.

- Sinh viên: Nguyễn Hậu Nghệ
- MSSV: 2124110311
- Lớp: CCQ2411F

## Cấu trúc Solution

| Project | Mô tả |
|---|---|
| `MiniSupermarket.API` | ASP.NET Core Web API (.NET 8), Swagger UI, xác thực JWT Bearer, dữ liệu lưu tạm In-Memory |
| `MiniSupermarket.WinForms` | Windows Forms App (.NET 8), dùng `HttpClient` + `System.Net.Http.Json` gọi API |

## Chức năng

- **Nhóm hàng (Categories)**: Xem danh sách, xem chi tiết, tìm kiếm theo tên, thêm, sửa, xóa.
- **Khách hàng (Customers)**: Xem danh sách, xem chi tiết, tìm kiếm theo tên hoặc số điện thoại, thêm (báo lỗi 409 nếu trùng số điện thoại), sửa, xóa.

### Chức năng Buổi 2 (Bảo mật JWT)

- **`AuthController`**: `POST /api/auth/login` kiểm tra tài khoản và cấp phát JWT Token (HS256, sống 2 giờ, chứa Claims `Name` và `Role`).
- **Cấu hình JWT** trong `Program.cs` (`AddAuthentication` + `AddJwtBearer`, `UseAuthentication()` đặt trước `UseAuthorization()`), khóa bí mật đọc từ `appsettings.json` (`JwtSettings:Secret`). Swagger UI có nút **Authorize** để dán token.
- **Phân quyền**:
  - `CategoriesController`: `[Authorize]` (đăng nhập là gọi được); `GET /api/categories/admin-dashboard` chỉ **Admin**; `GET /api/categories/staff-pos` cho **Admin, Cashier**.
  - `CustomersController`: `[Authorize(Roles = "Admin,Cashier")]`; riêng `DELETE` chỉ **Admin**.
- **Data Annotations** trên `Customer.cs` (`[Required]`, `[StringLength]`, `[RegularExpression]`, `[Range]`): dữ liệu sai trả về **400 BadRequest** kèm thông báo lỗi chi tiết.
- **WinForms**: `FormLogin` (màn hình khởi chạy đầu tiên), `SessionManager` lưu Token và Role, `GetAuthenticatedClient()` đính kèm `Bearer Token` vào mọi request; `FormCustomerManagement` khóa nút **Xóa** khi đăng nhập bằng Cashier.

### Tài khoản mẫu

| Tài khoản | Mật khẩu | Vai trò |
|---|---|---|
| `admin` | `123456` | Admin |
| `cashier` | `123456` | Cashier |

## Danh sách API

| Method | Endpoint | Chức năng |
|---|---|---|
| POST | `/api/auth/login` | Đăng nhập, nhận JWT Token (công khai) |
| GET | `/api/categories/admin-dashboard` | Kiểm tra quyền Admin (chỉ Admin) |
| GET | `/api/categories/staff-pos` | Kiểm tra quyền nhân viên (Admin, Cashier) |
| GET | `/api/categories` | Lấy danh sách nhóm hàng |
| GET | `/api/categories/{id}` | Lấy chi tiết nhóm hàng |
| GET | `/api/categories/search?keyword=` | Tìm kiếm nhóm hàng |
| POST | `/api/categories` | Thêm nhóm hàng |
| PUT | `/api/categories/{id}` | Cập nhật nhóm hàng |
| DELETE | `/api/categories/{id}` | Xóa nhóm hàng |
| GET | `/api/customers` | Lấy danh sách khách hàng |
| GET | `/api/customers/{id}` | Lấy chi tiết khách hàng |
| GET | `/api/customers/search?keyword=` | Tìm theo tên hoặc số điện thoại |
| POST | `/api/customers` | Thêm khách hàng |
| PUT | `/api/customers/{id}` | Cập nhật khách hàng |
| DELETE | `/api/customers/{id}` | Xóa khách hàng (**chỉ Admin**) |

## Hướng dẫn chạy

1. Mở `Mini-SuperMarket-NguyenHauNghe.sln` bằng Visual Studio 2022 (cần workload *ASP.NET and web development* và *.NET desktop development*).
2. Lần đầu chạy HTTPS, tin cậy chứng chỉ phát triển: `dotnet dev-certs https --trust`.
3. Kiểm thử Backend: chuột phải `MiniSupermarket.API` -> **Set as Startup Project** -> **F5** -> thử các endpoint trên Swagger UI.
4. Chạy cả 2 project: chuột phải Solution -> **Configure Startup Projects** -> **Multiple startup projects** -> đặt `MiniSupermarket.API` và `MiniSupermarket.WinForms` là **Start** -> **F5**.
5. Đăng nhập bằng `admin / 123456` hoặc `cashier / 123456`, rồi trên form chính chọn **Quản lý Nhóm hàng** hoặc **Quản lý Khách hàng**.

### Kịch bản kiểm thử trên Swagger UI

1. `GET /api/categories` khi chưa có Token -> **401 Unauthorized**.
2. `POST /api/auth/login` với `cashier / 123456` -> copy `token` -> bấm **Authorize** -> dán `Bearer <token>`.
3. `GET /api/categories/staff-pos` -> **200 OK**; `GET /api/categories/admin-dashboard` -> **403 Forbidden**.
4. Đăng nhập lại bằng `admin / 123456` -> `GET /api/categories/admin-dashboard` -> **200 OK**.
5. Với Token cashier: `POST /api/customers` có `phoneNumber = "12345"` hoặc `rewardPoints = -10` -> **400 BadRequest**; `DELETE /api/customers/1` -> **403**. Với Token admin -> **204 NoContent**.

> API chạy tại `https://localhost:7123` (cấu hình trong `Properties/launchSettings.json`). Nếu đổi port, sửa `BaseAddress` trong `SessionManager.cs`, `FormLogin.cs`, `FormCategoryManagement.cs` và `FormCustomerManagement.cs` cho khớp.
