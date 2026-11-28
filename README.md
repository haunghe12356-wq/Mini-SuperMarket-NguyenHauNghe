# Mini-SuperMarket-NguyenHauNghe

Bài thực hành Buổi 1 - Lập trình Ứng dụng .NET Core: **Hệ thống quản lý siêu thị mini** (Backend Web API + WinForms Client).

- Sinh viên: Nguyễn Hậu Nghệ
- MSSV: 2124110311
- Lớp: CCQ2411F

## Cấu trúc Solution

| Project | Mô tả |
|---|---|
| `MiniSupermarket.API` | ASP.NET Core Web API (.NET 8), Swagger UI, dữ liệu lưu tạm In-Memory |
| `MiniSupermarket.WinForms` | Windows Forms App (.NET 8), dùng `HttpClient` + `System.Net.Http.Json` gọi API |

## Chức năng

- **Nhóm hàng (Categories)**: Xem danh sách, xem chi tiết, tìm kiếm theo tên, thêm, sửa, xóa.
- **Khách hàng (Customers)**: Xem danh sách, xem chi tiết, tìm kiếm theo tên hoặc số điện thoại, thêm (báo lỗi 409 nếu trùng số điện thoại), sửa, xóa.

## Danh sách API

| Method | Endpoint | Chức năng |
|---|---|---|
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
| DELETE | `/api/customers/{id}` | Xóa khách hàng |

## Hướng dẫn chạy

1. Mở `Mini-SuperMarket-NguyenHauNghe.sln` bằng Visual Studio 2022 (cần workload *ASP.NET and web development* và *.NET desktop development*).
2. Lần đầu chạy HTTPS, tin cậy chứng chỉ phát triển: `dotnet dev-certs https --trust`.
3. Kiểm thử Backend: chuột phải `MiniSupermarket.API` -> **Set as Startup Project** -> **F5** -> thử các endpoint trên Swagger UI.
4. Chạy cả 2 project: chuột phải Solution -> **Configure Startup Projects** -> **Multiple startup projects** -> đặt `MiniSupermarket.API` và `MiniSupermarket.WinForms` là **Start** -> **F5**.
5. Trên form chính, chọn **Quản lý Nhóm hàng** hoặc **Quản lý Khách hàng**.

> API chạy tại `https://localhost:7123` (cấu hình trong `Properties/launchSettings.json`). Nếu đổi port, sửa `BaseAddress` trong `FormCategoryManagement.cs` và `FormCustomerManagement.cs` cho khớp.
