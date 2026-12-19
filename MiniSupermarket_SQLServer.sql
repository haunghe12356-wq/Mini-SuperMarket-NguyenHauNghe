/* =============================================================================
   MINI SUPERMARKET - SCRIPT SQL SERVER ĐẦY ĐỦ (BUỔI 3 + PHỤ LỤC 6 THỰC THỂ)
   Môn: Lập trình Ứng dụng .NET Core (229162)  |  SV: Nguyễn Hậu Nghệ - 2124110311
   Nội dung: tạo CSDL, 6 bảng (Users, Categories, Products, Customers, Orders,
             OrderDetails), khóa chính/ngoại, UNIQUE, CHECK, DEFAULT và dữ liệu mẫu.
   Số dòng mẫu: Users 15 | Categories 15 | Products 28 | Customers 15 | Orders 15
                | OrderDetails 30
   Cách chạy: mở SSMS -> New Query -> dán toàn bộ script -> Execute (F5).
   Script tạo lại CSDL từ đầu nên chạy lại nhiều lần được (sẽ XÓA dữ liệu cũ).
   Tên cột/bảng/kiểu dữ liệu khớp 100% với Model + Migration EF Core của dự án.
   ============================================================================= */

USE master;
GO
IF DB_ID(N'NguyenHauNghe_MiniSupermarketDb') IS NOT NULL
BEGIN
    ALTER DATABASE NguyenHauNghe_MiniSupermarketDb SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE NguyenHauNghe_MiniSupermarketDb;
END
GO
CREATE DATABASE NguyenHauNghe_MiniSupermarketDb COLLATE Vietnamese_CI_AS;
GO
USE NguyenHauNghe_MiniSupermarketDb;
GO

/* =============================================================================
   PHẦN 1: TẠO 6 BẢNG
   ============================================================================= */

-- 1. Users: tài khoản nhân viên
CREATE TABLE dbo.Users (
    UserId        INT IDENTITY(1,1) NOT NULL,
    Username      NVARCHAR(50)  NOT NULL,
    PasswordHash  NVARCHAR(MAX) NOT NULL,
    FullName      NVARCHAR(100) NOT NULL,
    [Role]        NVARCHAR(50)  NOT NULL,
    IsActive      BIT           NOT NULL CONSTRAINT DF_Users_IsActive DEFAULT (1),
    CONSTRAINT PK_Users PRIMARY KEY (UserId),
    CONSTRAINT CK_Users_Role CHECK ([Role] IN (N'Admin', N'Cashier', N'Warehouse'))
);
CREATE UNIQUE INDEX IX_Users_Username ON dbo.Users (Username);

-- 2. Categories: nhóm hàng
CREATE TABLE dbo.Categories (
    CategoryId    INT IDENTITY(1,1) NOT NULL,
    CategoryName  NVARCHAR(100) NOT NULL,
    [Description] NVARCHAR(255) NULL,
    CONSTRAINT PK_Categories PRIMARY KEY (CategoryId)
);
CREATE UNIQUE INDEX IX_Categories_CategoryName ON dbo.Categories (CategoryName);

-- 3. Products: hàng hóa và tồn kho (1 Category - N Products)
CREATE TABLE dbo.Products (
    ProductId     INT IDENTITY(1,1) NOT NULL,
    Barcode       NVARCHAR(50)  NOT NULL,
    ProductName   NVARCHAR(150) NOT NULL,
    Price         DECIMAL(18,2) NOT NULL CONSTRAINT DF_Products_Price DEFAULT (0),
    StockQuantity INT           NOT NULL CONSTRAINT DF_Products_Stock DEFAULT (0),
    CategoryId    INT           NOT NULL,
    CONSTRAINT PK_Products PRIMARY KEY (ProductId),
    CONSTRAINT FK_Products_Categories_CategoryId FOREIGN KEY (CategoryId)
        REFERENCES dbo.Categories (CategoryId),
    CONSTRAINT CK_Products_Price CHECK (Price >= 0),
    CONSTRAINT CK_Products_Stock CHECK (StockQuantity >= 0)
);
CREATE UNIQUE INDEX IX_Products_Barcode ON dbo.Products (Barcode);
CREATE INDEX IX_Products_CategoryId ON dbo.Products (CategoryId);

-- 4. Customers: khách hàng thân thiết
CREATE TABLE dbo.Customers (
    CustomerId     INT IDENTITY(1,1) NOT NULL,
    CustomerName   NVARCHAR(100) NOT NULL,
    PhoneNumber    VARCHAR(15)   NOT NULL,
    [Address]      NVARCHAR(200) NULL,
    RewardPoints   INT           NOT NULL CONSTRAINT DF_Customers_Points DEFAULT (0),
    MembershipRank NVARCHAR(50)  NOT NULL CONSTRAINT DF_Customers_Rank DEFAULT (N'Chuẩn'),
    CONSTRAINT PK_Customers PRIMARY KEY (CustomerId),
    CONSTRAINT CK_Customers_Points CHECK (RewardPoints >= 0)
);
CREATE UNIQUE INDEX IX_Customers_PhoneNumber ON dbo.Customers (PhoneNumber);

-- 5. Orders: hóa đơn bán lẻ (1 Customer - N Orders)
CREATE TABLE dbo.Orders (
    OrderId         INT IDENTITY(1,1) NOT NULL,
    OrderCode       NVARCHAR(50)  NOT NULL,
    CreatedDate     DATETIME2     NOT NULL CONSTRAINT DF_Orders_CreatedDate DEFAULT (SYSDATETIME()),
    CustomerId      INT           NOT NULL,
    CashierUsername NVARCHAR(50)  NOT NULL,
    TotalItems      INT           NOT NULL CONSTRAINT DF_Orders_TotalItems DEFAULT (0),
    FinalAmount     DECIMAL(18,2) NOT NULL CONSTRAINT DF_Orders_FinalAmount DEFAULT (0),
    RewardPoints    INT           NOT NULL CONSTRAINT DF_Orders_Points DEFAULT (0),
    CONSTRAINT PK_Orders PRIMARY KEY (OrderId),
    CONSTRAINT FK_Orders_Customers_CustomerId FOREIGN KEY (CustomerId)
        REFERENCES dbo.Customers (CustomerId),
    CONSTRAINT CK_Orders_Amount CHECK (FinalAmount >= 0 AND TotalItems >= 0 AND RewardPoints >= 0)
);
CREATE UNIQUE INDEX IX_Orders_OrderCode ON dbo.Orders (OrderCode);
CREATE INDEX IX_Orders_CustomerId ON dbo.Orders (CustomerId);

-- 6. OrderDetails: chi tiết hóa đơn (1 Order - N OrderDetails, 1 Product - N OrderDetails)
CREATE TABLE dbo.OrderDetails (
    OrderDetailId INT IDENTITY(1,1) NOT NULL,
    OrderId       INT           NOT NULL,
    ProductId     INT           NOT NULL,
    Quantity      INT           NOT NULL,
    UnitPrice     DECIMAL(18,2) NOT NULL,
    LineTotal     DECIMAL(18,2) NOT NULL,
    CONSTRAINT PK_OrderDetails PRIMARY KEY (OrderDetailId),
    CONSTRAINT FK_OrderDetails_Orders_OrderId FOREIGN KEY (OrderId)
        REFERENCES dbo.Orders (OrderId) ON DELETE CASCADE,
    CONSTRAINT FK_OrderDetails_Products_ProductId FOREIGN KEY (ProductId)
        REFERENCES dbo.Products (ProductId),
    CONSTRAINT CK_OrderDetails_Qty CHECK (Quantity >= 1),
    CONSTRAINT CK_OrderDetails_Line CHECK (LineTotal = Quantity * UnitPrice)
);
CREATE INDEX IX_OrderDetails_OrderId ON dbo.OrderDetails (OrderId);
CREATE INDEX IX_OrderDetails_ProductId ON dbo.OrderDetails (ProductId);
GO

/* =============================================================================
   PHẦN 2: DATA SEEDING (nạp theo thứ tự bảng cha trước, bảng con sau)
   ============================================================================= */

-- 2.1 Users (15 dòng; mật khẩu lưu dạng chuỗi giống Phụ lục - chỉ dùng cho môn học)
SET IDENTITY_INSERT dbo.Users ON;
INSERT INTO dbo.Users (UserId, Username, PasswordHash, FullName, [Role], IsActive) VALUES
    (1, 'admin', N'admin@123', N'Nguyễn Quản Trị', 'Admin', 1),
    (2, 'manager01', N'manager@123', N'Trần Cửa Hàng Trưởng', 'Admin', 1),
    (3, 'cashier', N'123456', N'Thu Ngân Mặc Định', 'Cashier', 1),
    (4, 'cashier01', N'cashier@123', N'Lê Thu Ngân 1', 'Cashier', 1),
    (5, 'cashier02', N'cashier@123', N'Phạm Thu Ngân 2', 'Cashier', 1),
    (6, 'cashier03', N'cashier@123', N'Hoàng Thu Ngân 3', 'Cashier', 1),
    (7, 'cashier04', N'cashier@123', N'Vũ Thu Ngân 4', 'Cashier', 1),
    (8, 'cashier05', N'cashier@123', N'Đỗ Thu Ngân 5', 'Cashier', 1),
    (9, 'cashier06', N'cashier@123', N'Ngô Thu Ngân 6', 'Cashier', 1),
    (10, 'cashier07', N'cashier@123', N'Bùi Thu Ngân 7', 'Cashier', 1),
    (11, 'cashier08', N'cashier@123', N'Mai Thu Ngân 8', 'Cashier', 1),
    (12, 'warehouse01', N'wh@123', N'Đặng Thủ Kho 1', 'Warehouse', 1),
    (13, 'warehouse02', N'wh@123', N'Trương Thủ Kho 2', 'Warehouse', 1),
    (14, 'warehouse03', N'wh@123', N'Lý Kiểm Kê', 'Warehouse', 1),
    (15, 'staff_lock', N'lock@123', N'Hồ Nhân Viên Nghỉ Việc', 'Cashier', 0);
SET IDENTITY_INSERT dbo.Users OFF;

-- 2.2 Categories (15 dòng)
SET IDENTITY_INSERT dbo.Categories ON;
INSERT INTO dbo.Categories (CategoryId, CategoryName, [Description]) VALUES
    (1, N'Bánh kẹo & Đồ ăn vặt', N'Snack khoai tây, bánh quy bơ, kẹo trái cây'),
    (2, N'Nước giải khát & Trà', N'Nước ngọt lon, nước khoáng thiên nhiên, trà xanh đóng chai'),
    (3, N'Sữa & Sản phẩm từ sữa', N'Sữa tươi tiệt trùng, sữa đặc, sữa chua ăn, phô mai lát'),
    (4, N'Mì gói & Thực phẩm ăn liền', N'Mì ăn liền, hủ tiếu, phở khô, cháo gói dinh dưỡng'),
    (5, N'Gia vị & Dầu ăn', N'Nước mắm cá cơm, hạt nêm, dầu ăn nguyên chất, muối i-ốt'),
    (6, N'Đồ hộp & Chế biến sẵn', N'Cá hộp sốt cà, thịt heo hầm hộp, pate gan, xúc xích ăn liền'),
    (7, N'Hóa phẩm tẩy rửa', N'Nước giặt xả, nước lau sàn nhà, nước rửa chén, bột tẩy'),
    (8, N'Chăm sóc cá nhân', N'Dầu gội đầu, sữa tắm dưỡng ẩm, kem đánh răng, xà phòng'),
    (9, N'Đồ gia dụng tiện ích', N'Màng bọc thực phẩm, túi rác sinh học, khăn giấy rút, pin tiểu'),
    (10, N'Rau củ tươi sạch', N'Cà chua bi, rau cải xanh, khoai tây, cà rốt Đà Lạt'),
    (11, N'Thịt tươi & Thủy sản', N'Thịt ba chỉ heo, ức gà phi lê, cá phi lê tươi sống'),
    (12, N'Thực phẩm đông lạnh', N'Bánh bao nhân thịt, há cảo hấp, cá viên, bò viên chiên'),
    (13, N'Cà phê & Ngũ cốc', N'Cà phê hòa tan 3in1, bột yến mạch, bột ngũ cốc dinh dưỡng'),
    (14, N'Văn phòng phẩm mini', N'Bút bi bấm, vở viết học sinh, kéo cắt giấy văn phòng'),
    (15, N'Vật tư đóng gói POS', N'Bao xốp quầy thu ngân, giấy in bill nhiệt k80, tem dán nhãn');
SET IDENTITY_INSERT dbo.Categories OFF;

-- 2.3 Products (28 dòng, phủ đủ 15 nhóm hàng)
SET IDENTITY_INSERT dbo.Products ON;
INSERT INTO dbo.Products (ProductId, Barcode, ProductName, Price, StockQuantity, CategoryId) VALUES
    (1, '893456789001', N'Snack Khoai Tây O''Star Gói 60g', 12500, 150, 1),
    (2, '893456789002', N'Bánh Quy Bơ Danisa Hộp Thiếc 454g', 135000, 40, 1),
    (3, '893456789003', N'Kẹo Dẻo Chupa Chups Hương Trái Cây 90g', 15000, 120, 1),
    (4, '893456789004', N'Bánh Chocopie Orion Hộp 12 Cái', 54000, 60, 1),
    (5, '893456789005', N'Nước Ngọt Coca Cola Lon 320ml', 10000, 320, 2),
    (6, '893456789006', N'Nước Khoáng Thiên Nhiên Lavie Chai 500ml', 6000, 200, 2),
    (7, '893456789007', N'Trà Xanh Không Độ Chai 455ml', 11000, 180, 2),
    (8, '893456789008', N'Nước Tăng Lực Red Bull Lon 250ml', 14500, 150, 2),
    (9, '893456789009', N'Sữa Tươi Tiệt Trùng Vinamilk Có Đường 1L', 34500, 85, 3),
    (10, '893456789010', N'Phô Mai Con Bò Cười Hộp 8 Miếng', 39000, 60, 3),
    (11, '893456789011', N'Sữa Chua Ăn Vinamilk Có Đường Lốc 4 Hộp', 28000, 95, 3),
    (12, '893456789012', N'Sữa Đặc Có Đường Ông Thọ Lon 380g', 26000, 110, 3),
    (13, '893456789013', N'Mì Tôm Hảo Hảo Chua Cay Gói 75g', 4500, 500, 4),
    (14, '893456789014', N'Phở Bò Đệ Nhất Gói 68g', 8500, 140, 4),
    (15, '893456789015', N'Mì Trộn Tương Đen Koreno Gói 115g', 14000, 80, 4),
    (16, '893456789016', N'Dầu Ăn Simply Nguyên Chất Can 2L', 125000, 45, 5),
    (17, '893456789017', N'Nước Mắm Nam Ngư Đệ Nhị Chai 900ml', 30000, 90, 5),
    (18, '893456789018', N'Hạt Nêm Knorr Từ Thịt Thăn Gói 400g', 36000, 75, 5),
    (19, '893456789019', N'Cá Nục Sốt Cà Ba Cô Gái Hộp 155g', 19000, 130, 6),
    (20, '893456789020', N'Nước Rửa Chén Sunlight Chanh Chai 750g', 29000, 80, 7),
    (21, '893456789021', N'Dầu Gội Clear Men Chai 630g', 165000, 35, 8),
    (22, '893456789022', N'Khăn Giấy Rút Pulppy Gói 180 Tờ', 22000, 100, 9),
    (23, '893456789023', N'Cà Chua Bi Đà Lạt Khay 300g', 25000, 50, 10),
    (24, '893456789024', N'Thịt Ba Chỉ Heo Khay 500g', 78000, 30, 11),
    (25, '893456789025', N'Bò Viên Cầu Tre Gói 500g', 69000, 40, 12),
    (26, '893456789026', N'Cà Phê Hòa Tan G7 3in1 Hộp 16 Gói', 52000, 70, 13),
    (27, '893456789027', N'Bút Bi Thiên Long TL-027 Cây', 4000, 300, 14),
    (28, '893456789028', N'Giấy In Bill Nhiệt K80 Cuộn', 18000, 200, 15);
SET IDENTITY_INSERT dbo.Products OFF;

-- 2.4 Customers (15 dòng)
SET IDENTITY_INSERT dbo.Customers ON;
INSERT INTO dbo.Customers (CustomerId, CustomerName, PhoneNumber, [Address], RewardPoints, MembershipRank) VALUES
    (1, N'Trần Văn Hoàng', '0903123456', N'123 Lê Lợi, Quận 1, TPHCM', 120, N'Bạc'),
    (2, N'Nguyễn Thị Kim Loan', '0918234567', N'45 Điện Biên Phủ, Quận Bình Thạnh, TPHCM', 350, N'Vàng'),
    (3, N'Lê Minh Trí', '0977345678', N'88 Nam Kỳ Khởi Nghĩa, Quận 3, TPHCM', 45, N'Chuẩn'),
    (4, N'Phạm Hồng Nhung', '0988456789', N'102 Quang Trung, Quận Gò Vấp, TPHCM', 520, N'Bạch Kim'),
    (5, N'Võ Thành Nam', '0909567890', N'15 Phan Xích Long, Quận Phú Nhuận, TPHCM', 80, N'Chuẩn'),
    (6, N'Đỗ Thị Mỹ Duyên', '0933678901', N'234 Hoàng Văn Thụ, Quận Tân Bình, TPHCM', 210, N'Bạc'),
    (7, N'Hoàng Quốc Bảo', '0944789012', N'312 Ba Tháng Hai, Quận 10, TPHCM', 15, N'Chuẩn'),
    (8, N'Bùi Lan Hương', '0966890123', N'56 Nguyễn Thị Thập, Quận 7, TPHCM', 410, N'Vàng'),
    (9, N'Đặng Tuấn Kiệt', '0922901234', N'79 Kinh Dương Vương, Quận Bình Tân, TPHCM', 95, N'Chuẩn'),
    (10, N'Ngô Thanh Vân', '0971012345', N'18 Hoàng Diệu, Quận 4, TPHCM', 650, N'Bạch Kim'),
    (11, N'Trương Đình Trọng', '0982123456', N'405 Lê Văn Khương, Quận 12, TPHCM', 30, N'Chuẩn'),
    (12, N'Lý Mỹ Lệ', '0904234567', N'123 Long Thuận, TP. Thủ Đức, TPHCM', 180, N'Bạc'),
    (13, N'Vũ Đức Thịnh', '0915345678', N'67 Lũy Bán Bích, Quận Tân Phú, TPHCM', 290, N'Bạc'),
    (14, N'Phan Bích Thủy', '0936456789', N'142 Phạm Thế Hiển, Quận 8, TPHCM', 480, N'Vàng'),
    (15, N'Dương Gia Huy', '0977567890', N'89 An Dương Vương, Quận 5, TPHCM', 0, N'Chuẩn');
SET IDENTITY_INSERT dbo.Customers OFF;

-- 2.5 Orders (15 dòng; TotalItems / FinalAmount / RewardPoints được tính lại ở bước 2.7)
SET IDENTITY_INSERT dbo.Orders ON;
INSERT INTO dbo.Orders (OrderId, OrderCode, CreatedDate, CustomerId, CashierUsername, TotalItems, FinalAmount, RewardPoints) VALUES
    (1, 'HD20261001-001', '2026-10-01 08:30:00', 1, 'cashier01', 0, 0, 0),
    (2, 'HD20261001-002', '2026-10-01 09:15:00', 2, 'cashier01', 0, 0, 0),
    (3, 'HD20261001-003', '2026-10-01 10:00:00', 3, 'cashier02', 0, 0, 0),
    (4, 'HD20261002-001', '2026-10-02 08:45:00', 4, 'cashier02', 0, 0, 0),
    (5, 'HD20261002-002', '2026-10-02 11:20:00', 5, 'cashier03', 0, 0, 0),
    (6, 'HD20261003-001', '2026-10-03 14:10:00', 6, 'cashier03', 0, 0, 0),
    (7, 'HD20261003-002', '2026-10-03 16:40:00', 7, 'cashier04', 0, 0, 0),
    (8, 'HD20261004-001', '2026-10-04 09:05:00', 8, 'cashier04', 0, 0, 0),
    (9, 'HD20261004-002', '2026-10-04 13:30:00', 9, 'cashier05', 0, 0, 0),
    (10, 'HD20261005-001', '2026-10-05 10:50:00', 10, 'cashier05', 0, 0, 0),
    (11, 'HD20261005-002', '2026-10-05 17:15:00', 11, 'cashier06', 0, 0, 0),
    (12, 'HD20261006-001', '2026-10-06 08:20:00', 12, 'cashier06', 0, 0, 0),
    (13, 'HD20261006-002', '2026-10-06 15:00:00', 13, 'cashier07', 0, 0, 0),
    (14, 'HD20261007-001', '2026-10-07 12:10:00', 14, 'cashier07', 0, 0, 0),
    (15, 'HD20261007-002', '2026-10-07 18:45:00', 15, 'cashier01', 0, 0, 0);
SET IDENTITY_INSERT dbo.Orders OFF;

-- 2.6 OrderDetails (30 dòng, mỗi hóa đơn có ít nhất 1 dòng; đơn giá = giá niêm yết trong Products)
SET IDENTITY_INSERT dbo.OrderDetails ON;
INSERT INTO dbo.OrderDetails (OrderDetailId, OrderId, ProductId, Quantity, UnitPrice, LineTotal) VALUES
    (1, 1, 5, 1, 10000, 10000),
    (2, 1, 1, 1, 12500, 12500),
    (3, 1, 9, 1, 34500, 34500),
    (4, 2, 2, 1, 135000, 135000),
    (5, 2, 5, 1, 10000, 10000),
    (6, 3, 13, 10, 4500, 45000),
    (7, 4, 9, 4, 34500, 138000),
    (8, 5, 9, 1, 34500, 34500),
    (9, 5, 10, 1, 39000, 39000),
    (10, 6, 4, 1, 54000, 54000),
    (11, 6, 7, 1, 11000, 11000),
    (12, 7, 6, 5, 6000, 30000),
    (13, 8, 16, 1, 125000, 125000),
    (14, 8, 17, 1, 30000, 30000),
    (15, 9, 3, 2, 15000, 30000),
    (16, 9, 7, 1, 11000, 11000),
    (17, 9, 8, 1, 14500, 14500),
    (18, 10, 4, 2, 54000, 108000),
    (19, 10, 18, 2, 36000, 72000),
    (20, 11, 13, 6, 4500, 27000),
    (21, 11, 14, 2, 8500, 17000),
    (22, 12, 26, 1, 52000, 52000),
    (23, 12, 12, 1, 26000, 26000),
    (24, 12, 20, 1, 29000, 29000),
    (25, 13, 11, 2, 28000, 56000),
    (26, 13, 19, 1, 19000, 19000),
    (27, 14, 16, 1, 125000, 125000),
    (28, 15, 23, 1, 25000, 25000),
    (29, 15, 6, 2, 6000, 12000),
    (30, 15, 27, 1, 4000, 4000);
SET IDENTITY_INSERT dbo.OrderDetails OFF;

-- 2.7 Đồng bộ tổng hóa đơn từ chi tiết: số món, tổng tiền, điểm thưởng (10.000đ = 1 điểm)
UPDATE o
SET    o.TotalItems   = d.SumQty,
       o.FinalAmount  = d.SumAmount,
       o.RewardPoints = CAST(d.SumAmount / 10000 AS INT)
FROM   dbo.Orders o
JOIN  (SELECT OrderId, SUM(Quantity) AS SumQty, SUM(LineTotal) AS SumAmount
       FROM dbo.OrderDetails GROUP BY OrderId) d ON d.OrderId = o.OrderId;
GO

/* =============================================================================
   PHẦN 3: ĐỒNG BỘ VỚI EF CORE (để API không tạo lại bảng khi chạy)
   Program.cs gọi Database.Migrate(). Hai dòng dưới đánh dấu 2 migration của
   dự án (InitialCreateDatabase, AddCustomersTable) là đã áp dụng.
   ============================================================================= */
CREATE TABLE dbo.__EFMigrationsHistory (
    MigrationId    NVARCHAR(150) NOT NULL,
    ProductVersion NVARCHAR(32)  NOT NULL,
    CONSTRAINT PK___EFMigrationsHistory PRIMARY KEY (MigrationId)
);
INSERT INTO dbo.__EFMigrationsHistory (MigrationId, ProductVersion) VALUES
    (N'20261219010000_InitialCreateDatabase', N'8.0.11'),
    (N'20261219010100_AddCustomersTable',     N'8.0.11');
GO

/* =============================================================================
   PHẦN 4: KIỂM TRA KẾT QUẢ (đối soát theo tiêu chí nghiệm thu của Phụ lục)
   ============================================================================= */

-- 4.1 Đếm số dòng từng bảng
SELECT N'Users' AS TableName, COUNT(*) AS TotalRows FROM dbo.Users
UNION ALL SELECT N'Categories',   COUNT(*) FROM dbo.Categories
UNION ALL SELECT N'Products',     COUNT(*) FROM dbo.Products
UNION ALL SELECT N'Customers',    COUNT(*) FROM dbo.Customers
UNION ALL SELECT N'Orders',       COUNT(*) FROM dbo.Orders
UNION ALL SELECT N'OrderDetails', COUNT(*) FROM dbo.OrderDetails;

-- 4.2 Sản phẩm kèm tên nhóm hàng (tương đương Eager Loading .Include - Bài tập 1)
SELECT p.ProductId, p.Barcode, p.ProductName, c.CategoryName, p.Price, p.StockQuantity
FROM   dbo.Products p
JOIN   dbo.Categories c ON c.CategoryId = p.CategoryId
ORDER BY c.CategoryId, p.ProductId;

-- 4.3 Sản phẩm sắp hết hàng (tồn kho <= 40) - Bài tập 2 (IsLowStock; ngưỡng đề bài là 20, dữ liệu mẫu không có SP nào <= 20 nên dùng 40 để thấy kết quả)
SELECT ProductId, ProductName, StockQuantity,
       CASE WHEN StockQuantity <= 40 THEN 1 ELSE 0 END AS IsLowStock
FROM   dbo.Products
WHERE  StockQuantity <= 40
ORDER BY StockQuantity;

-- 4.4 Hóa đơn kèm khách hàng, thu ngân
SELECT o.OrderCode, o.CreatedDate, c.CustomerName, o.CashierUsername,
       o.TotalItems, o.FinalAmount, o.RewardPoints
FROM   dbo.Orders o
JOIN   dbo.Customers c ON c.CustomerId = o.CustomerId
ORDER BY o.OrderId;

-- 4.5 Chi tiết từng hóa đơn
SELECT o.OrderCode, p.ProductName, d.Quantity, d.UnitPrice, d.LineTotal
FROM   dbo.OrderDetails d
JOIN   dbo.Orders   o ON o.OrderId   = d.OrderId
JOIN   dbo.Products p ON p.ProductId = d.ProductId
ORDER BY o.OrderId, d.OrderDetailId;

-- 4.6 Doanh thu theo nhóm hàng
SELECT c.CategoryName, SUM(d.Quantity) AS SoLuongBan, SUM(d.LineTotal) AS DoanhThu
FROM   dbo.OrderDetails d
JOIN   dbo.Products   p ON p.ProductId  = d.ProductId
JOIN   dbo.Categories c ON c.CategoryId = p.CategoryId
GROUP BY c.CategoryName
ORDER BY DoanhThu DESC;

-- 4.7 Kiểm tra tính nhất quán: mọi hóa đơn phải khớp tổng chi tiết (kết quả phải rỗng)
SELECT o.OrderCode, o.FinalAmount, x.SumAmount
FROM   dbo.Orders o
JOIN  (SELECT OrderId, SUM(LineTotal) AS SumAmount FROM dbo.OrderDetails GROUP BY OrderId) x
       ON x.OrderId = o.OrderId
WHERE  o.FinalAmount <> x.SumAmount;
GO
