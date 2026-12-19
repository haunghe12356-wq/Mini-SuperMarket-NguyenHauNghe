# Daiso Mini – Phần mềm bán lẻ và quản lý tồn kho

## Buổi 4 – Giao diện một cửa sổ

FormMain là khung điều hướng gồm thanh bên, tiêu đề và vùng nội dung. Các form được nhúng vào vùng nội dung khi chọn chức năng. Form cũ được giải phóng khi chuyển màn hình.

| Màn hình | Chức năng hiện có |
|---|---|
| FormPOS | Nhập mã vạch, lập giỏ, kiểm tra số lượng theo tồn kho đã tải, tính tổng và tiền thừa |
| FormProductManagement | Xem sản phẩm, tìm theo tên hoặc mã vạch, lọc hàng tồn không quá 20 |
| FormCategoryManagement | Quản lý nhóm hàng |
| FormCustomerManagement | Quản lý khách hàng |
| FormQuickReport | Báo cáo doanh thu theo ngày |
| FormStockMovement | Nhập hoặc xuất số lượng tồn kho |

**Phạm vi hiện tại:** POS lưu hóa đơn và trừ tồn kho trong một giao dịch SQL Server. Thanh toán yêu cầu số điện thoại khách hàng đã đăng ký. Báo cáo nhanh hiển thị số hóa đơn, doanh thu và mặt hàng bán chạy theo ngày. Màn hình tồn kho hiện chỉ hiển thị dữ liệu. Điều hướng theo vai trò và quản trị tài khoản chưa hoàn tất.

Chạy API và WinForms theo hướng dẫn bên dưới. API cần SQL Server và địa chỉ API phải khớp với địa chỉ cấu hình trong ứng dụng.

---
# Mini-SuperMarket-NguyenHauNghe

Bài thực hành Buổi 1 + Buổi 2 + Buổi 3 - Lập trình Ứng dụng .NET Core: **Hệ thống quản lý siêu thị mini** (Backend Web API + WinForms Client).

- **Buổi 1:** CRUD Nhóm hàng (Categories) và Khách hàng (Customers).
- **Buổi 2:** Bảo mật & phân quyền **JWT** cho Web API, Data Annotations cho Customer, màn hình đăng nhập `FormLogin` + `SessionManager` trên WinForms.
- **Buổi 3:** Tích hợp **SQL Server** + **Entity Framework Core Code-First** (Migrations, LINQ async/await), thay dữ liệu In-Memory bằng CSDL thật cho Categories và Customers.

- Sinh viên: Nguyễn Hậu Nghệ
- MSSV: 2124110311
- Lớp: CCQ2411F

## Cấu trúc Solution

| Project | Mô tả |
|---|---|
| `MiniSupermarket.API` | ASP.NET Core Web API (.NET 8), Swagger UI, xác thực JWT Bearer, lưu dữ liệu vào SQL Server bằng EF Core Code-First |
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
- **Đăng xuất**: nút **Đăng xuất** trên `FormMain` hỏi xác nhận, đóng các form quản lý đang mở, xóa Token/Role bằng `SessionManager.Clear()` rồi quay về `FormLogin` để đăng nhập lại (tắt `FormMain` bằng nút X vẫn thoát ứng dụng).

### Chức năng Buổi 3 (SQL Server + EF Core Code-First)

- **Gói NuGet** (MiniSupermarket.API): `Microsoft.EntityFrameworkCore.SqlServer`, `Microsoft.EntityFrameworkCore.Tools`, `Microsoft.EntityFrameworkCore.Design` (bản 8.0.11).
- **Models** có Data Annotations ánh xạ bảng: `Category` (`Categories`), `Product` (`Products`, khóa ngoại `CategoryId` -> quan hệ 1 - N với `Category`), `Customer` (`Customers`).
- **`Data/SupermarketDbContext.cs`**: khai báo `DbSet<Category>`, `DbSet<Product>`, `DbSet<Customer>`; **Data Seeding** 5 nhóm hàng và 3 khách hàng mẫu; số điện thoại khách hàng là duy nhất (Unique Index).
- **Chuỗi kết nối** `ConnectionStrings:DefaultConnection` trong `appsettings.json` (CSDL `NguyenHauNghe_MiniSupermarketDb`), đăng ký bằng `AddDbContext<SupermarketDbContext>(UseSqlServer)` trong `Program.cs`.
- **`CategoriesController`, `CustomersController`** truy vấn SQL Server bằng EF Core (`ToListAsync`, `FindAsync`, `AnyAsync`, `SaveChangesAsync`, `AsNoTracking`) theo async/await; vẫn giữ nguyên phân quyền JWT của Buổi 2. Cập nhật khách hàng trùng số điện thoại với người khác trả về **409 Conflict**.
- **WinForms** không cần sửa: dữ liệu thao tác trên `FormCategoryManagement` / `FormCustomerManagement` được lưu vĩnh viễn trong SQL Server, tắt và mở lại ứng dụng vẫn còn.


### Phụ lục Buổi 3: 6 thực thể + Data Seeding toàn diện

- **6 Model**: `User`, `Category`, `Product`, `Customer`, `Order`, `OrderDetail` (Data Annotations, quan hệ 1-N, Unique Index cho Username/CategoryName/Barcode/PhoneNumber/OrderCode; khóa ngoại dùng `Restrict` để không xóa nhầm dữ liệu cha đang có dữ liệu con, riêng `OrderDetails` xóa theo hóa đơn).
- **Data Seeding** trong `SupermarketDbContext`: Users 15, Categories 15, Products 28, Customers 15, Orders 15, OrderDetails 30 (tổng tiền/số món/điểm thưởng của hóa đơn khớp với chi tiết).
- **`ProductsController`** (`/api/products`): CRUD, `with-category` (Eager Loading `.Include`), `low-stock` (bài tập `IsLowStock`), `barcode/{barcode}`, `search`. Thêm/sửa/xóa chỉ Admin.
- Xóa nhóm hàng / khách hàng / sản phẩm đang có dữ liệu liên quan trả về **409 Conflict** kèm thông báo.
- **Script SQL Server**: `MiniSupermarket_SQLServer.sql` tạo toàn bộ CSDL + dữ liệu bằng SSMS (không cần Migration).

Có 2 cách tạo CSDL (chọn MỘT):

1. **Migration (đúng bài giảng)** - Package Manager Console, Default project = `MiniSupermarket.API`:

```
Add-Migration InitFullDatabaseWithSeedData
Update-Database
```

2. **Script SQL**: mở SSMS, chạy `MiniSupermarket_SQLServer.sql`, sau đó chỉ cần chạy API. Không chạy `Add-Migration` nếu đã dùng cách này.

#### Migrations (đã tạo sẵn trong thư mục `MiniSupermarket.API/Migrations`)

- `InitialCreateDatabase`: tạo bảng `Categories`, `Products` và nạp 5 nhóm hàng mẫu.
- `AddCustomersTable`: tạo bảng `Customers` (số điện thoại duy nhất) và nạp 3 khách hàng mẫu.

Có 2 cách tạo CSDL `NguyenHauNghe_MiniSupermarketDb`:

1. **Tự động**: chỉ cần chạy API (F5), `Program.cs` gọi `Database.Migrate()` khi khởi động để tạo CSDL, bảng và dữ liệu mẫu.
2. **Thủ công**: mở **Tools -> NuGet Package Manager -> Package Manager Console**, chọn *Default project* = `MiniSupermarket.API`, rồi chạy:

```
Update-Database
```

Muốn tự sinh lại Migration theo đúng quy trình của tài liệu: xóa thư mục `Migrations` và CSDL cũ (`Drop-Database`), sau đó chạy `Add-Migration InitialCreateDatabase`, `Add-Migration AddCustomersTable` và `Update-Database`.

> Chuỗi kết nối mặc định dùng Windows Authentication (`Server=localhost`). Nếu dùng máy phòng máy với tài khoản `sa` (sau khi đặt lại mật khẩu bằng `ALTER LOGIN sa WITH PASSWORD = '123456';` trong SSMS), đổi thành:
> `Server=.;Database=NguyenHauNghe_MiniSupermarketDb;User Id=sa;Password=123456;MultipleActiveResultSets=true;TrustServerCertificate=True` (SQL Express: `Server=.\SQLEXPRESS`).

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
5. Cần cài sẵn SQL Server (hoặc SQL Express) và kiểm tra chuỗi kết nối; CSDL sẽ tự được tạo khi API chạy lần đầu (xem phần *Chức năng Buổi 3*).
6. Đăng nhập bằng `admin / 123456` hoặc `cashier / 123456`, rồi trên form chính chọn **Quản lý Nhóm hàng** hoặc **Quản lý Khách hàng**.

### Kịch bản kiểm thử trên Swagger UI

1. `GET /api/categories` khi chưa có Token -> **401 Unauthorized**.
2. `POST /api/auth/login` với `cashier / 123456` -> copy `token` -> bấm **Authorize** -> dán `Bearer <token>`.
3. `GET /api/categories/staff-pos` -> **200 OK**; `GET /api/categories/admin-dashboard` -> **403 Forbidden**.
4. Đăng nhập lại bằng `admin / 123456` -> `GET /api/categories/admin-dashboard` -> **200 OK**.
5. Với Token cashier: `POST /api/customers` có `phoneNumber = "12345"` hoặc `rewardPoints = -10` -> **400 BadRequest**; `DELETE /api/customers/1` -> **403**. Với Token admin -> **204 NoContent**.

> API chạy tại `https://localhost:7123` (cấu hình trong `Properties/launchSettings.json`). Nếu đổi port, sửa `BaseAddress` trong `SessionManager.cs`, `FormLogin.cs`, `FormCategoryManagement.cs` và `FormCustomerManagement.cs` cho khớp.



