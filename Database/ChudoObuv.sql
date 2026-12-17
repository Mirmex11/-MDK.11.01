USE master;
GO

IF DB_ID(N'ChudoObuv') IS NOT NULL
BEGIN
    ALTER DATABASE ChudoObuv SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE ChudoObuv;
END;
GO

CREATE DATABASE ChudoObuv COLLATE Cyrillic_General_CI_AS;
GO

USE ChudoObuv;
GO

IF DB_NAME() <> N'ChudoObuv'
BEGIN
    RAISERROR(N'База данных ChudoObuv не создана. Проверьте права на создание баз данных.', 16, 1);
    SET NOEXEC ON;
END;
GO

SET NOCOUNT ON;
GO

CREATE TABLE dbo.Roles
(
    RoleId   INT IDENTITY(1, 1) NOT NULL,
    RoleName NVARCHAR(50)       NOT NULL,
    CONSTRAINT PK_Roles PRIMARY KEY (RoleId),
    CONSTRAINT UQ_Roles_RoleName UNIQUE (RoleName)
);
GO

CREATE TABLE dbo.Users
(
    UserId     INT IDENTITY(1, 1) NOT NULL,
    Login      NVARCHAR(50)       NOT NULL,
    LastName   NVARCHAR(50)       NOT NULL,
    FirstName  NVARCHAR(50)       NOT NULL,
    MiddleName NVARCHAR(50)       NULL,
    RoleId     INT                NOT NULL,
    CONSTRAINT PK_Users PRIMARY KEY (UserId),
    CONSTRAINT UQ_Users_Login UNIQUE (Login),
    CONSTRAINT FK_Users_Roles FOREIGN KEY (RoleId) REFERENCES dbo.Roles (RoleId)
);
GO

CREATE TABLE dbo.Categories
(
    CategoryId   INT IDENTITY(1, 1) NOT NULL,
    CategoryName NVARCHAR(100)      NOT NULL,
    CONSTRAINT PK_Categories PRIMARY KEY (CategoryId),
    CONSTRAINT UQ_Categories_CategoryName UNIQUE (CategoryName)
);
GO

CREATE TABLE dbo.Subcategories
(
    SubcategoryId   INT IDENTITY(1, 1) NOT NULL,
    CategoryId      INT                NOT NULL,
    SubcategoryName NVARCHAR(100)      NOT NULL,
    CONSTRAINT PK_Subcategories PRIMARY KEY (SubcategoryId),
    CONSTRAINT UQ_Subcategories_Category_Name UNIQUE (CategoryId, SubcategoryName),
    CONSTRAINT FK_Subcategories_Categories FOREIGN KEY (CategoryId) REFERENCES dbo.Categories (CategoryId)
);
GO

CREATE TABLE dbo.Manufacturers
(
    ManufacturerId   INT IDENTITY(1, 1) NOT NULL,
    ManufacturerName NVARCHAR(100)      NOT NULL,
    CONSTRAINT PK_Manufacturers PRIMARY KEY (ManufacturerId),
    CONSTRAINT UQ_Manufacturers_ManufacturerName UNIQUE (ManufacturerName)
);
GO

CREATE TABLE dbo.Products
(
    ProductId      INT IDENTITY(1, 1) NOT NULL,
    ProductName    NVARCHAR(200)      NOT NULL,
    SubcategoryId  INT                NOT NULL,
    ManufacturerId INT                NOT NULL,
    Description    NVARCHAR(1000)     NULL,
    Composition    NVARCHAR(1000)     NULL,
    Price          DECIMAL(10, 2)     NOT NULL,
    ImageFileName  NVARCHAR(100)      NULL,
    CONSTRAINT PK_Products PRIMARY KEY (ProductId),
    CONSTRAINT UQ_Products_Name_Manufacturer UNIQUE (ProductName, ManufacturerId),
    CONSTRAINT FK_Products_Subcategories FOREIGN KEY (SubcategoryId) REFERENCES dbo.Subcategories (SubcategoryId),
    CONSTRAINT FK_Products_Manufacturers FOREIGN KEY (ManufacturerId) REFERENCES dbo.Manufacturers (ManufacturerId),
    CONSTRAINT CK_Products_Price CHECK (Price > 0)
);
GO

CREATE TABLE dbo.Sizes
(
    SizeId    INT IDENTITY(1, 1) NOT NULL,
    SizeValue DECIMAL(4, 1)      NOT NULL,
    CONSTRAINT PK_Sizes PRIMARY KEY (SizeId),
    CONSTRAINT UQ_Sizes_SizeValue UNIQUE (SizeValue),
    CONSTRAINT CK_Sizes_SizeValue CHECK (SizeValue > 0)
);
GO

CREATE TABLE dbo.StockItems
(
    StockItemId INT IDENTITY(1, 1) NOT NULL,
    ProductId   INT                NOT NULL,
    SizeId      INT                NOT NULL,
    Quantity    INT                NOT NULL,
    CONSTRAINT PK_StockItems PRIMARY KEY (StockItemId),
    CONSTRAINT UQ_StockItems_Product_Size UNIQUE (ProductId, SizeId),
    CONSTRAINT FK_StockItems_Products FOREIGN KEY (ProductId) REFERENCES dbo.Products (ProductId) ON DELETE CASCADE,
    CONSTRAINT FK_StockItems_Sizes FOREIGN KEY (SizeId) REFERENCES dbo.Sizes (SizeId),
    CONSTRAINT CK_StockItems_Quantity CHECK (Quantity >= 0)
);
GO

CREATE TABLE dbo.Orders
(
    OrderId   INT IDENTITY(1, 1) NOT NULL,
    OrderDate DATE               NOT NULL,
    UserId    INT                NOT NULL,
    CONSTRAINT PK_Orders PRIMARY KEY (OrderId),
    CONSTRAINT FK_Orders_Users FOREIGN KEY (UserId) REFERENCES dbo.Users (UserId)
);
GO

CREATE TABLE dbo.OrderItems
(
    OrderItemId INT IDENTITY(1, 1) NOT NULL,
    OrderId     INT                NOT NULL,
    StockItemId INT                NOT NULL,
    Quantity    INT                NOT NULL,
    UnitPrice   DECIMAL(10, 2)     NOT NULL,
    CONSTRAINT PK_OrderItems PRIMARY KEY (OrderItemId),
    CONSTRAINT UQ_OrderItems_Order_StockItem UNIQUE (OrderId, StockItemId),
    CONSTRAINT FK_OrderItems_Orders FOREIGN KEY (OrderId) REFERENCES dbo.Orders (OrderId) ON DELETE CASCADE,
    CONSTRAINT FK_OrderItems_StockItems FOREIGN KEY (StockItemId) REFERENCES dbo.StockItems (StockItemId),
    CONSTRAINT CK_OrderItems_Quantity CHECK (Quantity > 0),
    CONSTRAINT CK_OrderItems_UnitPrice CHECK (UnitPrice >= 0)
);
GO

CREATE INDEX IX_Products_SubcategoryId ON dbo.Products (SubcategoryId);
CREATE INDEX IX_Products_ManufacturerId ON dbo.Products (ManufacturerId);
CREATE INDEX IX_Orders_OrderDate ON dbo.Orders (OrderDate);
CREATE INDEX IX_Orders_UserId ON dbo.Orders (UserId);
CREATE INDEX IX_OrderItems_StockItemId ON dbo.OrderItems (StockItemId);
GO

SET IDENTITY_INSERT dbo.Roles ON;
INSERT INTO dbo.Roles (RoleId, RoleName)
VALUES
    (1, N'Администратор'),
    (2, N'Менеджер'),
    (3, N'Авторизованный пользователь');
SET IDENTITY_INSERT dbo.Roles OFF;
GO

SET IDENTITY_INSERT dbo.Users ON;
INSERT INTO dbo.Users (UserId, Login, LastName, FirstName, MiddleName, RoleId)
VALUES
    (1, N'isivanov', N'Иванов', N'Иван', N'Сергеевич', 1),
    (2, N'papetrov', N'Петров', N'Пётр', N'Алексеевич', 2),
    (3, N'asidorova', N'Сидорова', N'Анна', N'Дмитриевна', 3),
    (4, N'ekuznetsova', N'Кузнецова', N'Екатерина', N'Андреевна', 2),
    (5, N'dsmirnov', N'Смирнов', N'Дмитрий', N'Владимирович', 3),
    (6, N'apopov', N'Попов', N'Алексей', N'Николаевич', 1),
    (7, N'ovasileva', N'Васильева', N'Ольга', N'Игоревна', 3),
    (8, N'psokolov', N'Соколов', N'Павел', N'Викторович', 2),
    (9, N'tmikhailova', N'Михайлова', N'Татьяна', N'Юрьевна', 3),
    (10, N'nnovikova', N'Новикова', N'Наталья', N'Сергеевна', 2),
    (11, N'afedorov', N'Фёдоров', N'Андрей', N'Максимович', 1),
    (12, N'smorozov', N'Морозов', N'Сергей', N'Павлович', 3),
    (13, N'jvolkova', N'Волкова', N'Юлия', N'Александровна', 2),
    (14, N'aalekseev', N'Алексеев', N'Артём', N'Евгеньевич', 3),
    (15, N'ilebedeva', N'Лебедева', N'Ирина', N'Владимировна', 3),
    (16, N'negorov', N'Егоров', N'Никита', N'Денисович', 2),
    (17, N'epavlova', N'Павлова', N'Елена', N'Петровна', 3),
    (18, N'rkozlov', N'Козлов', N'Роман', N'Олегович', 1),
    (19, N'vstepanova', N'Степанова', N'Виктория', N'Романовна', 2),
    (20, N'vnikolaev', N'Николаев', N'Владимир', N'Иванович', 3);
SET IDENTITY_INSERT dbo.Users OFF;
GO

SET IDENTITY_INSERT dbo.Categories ON;
INSERT INTO dbo.Categories (CategoryId, CategoryName)
VALUES
    (1, N'Детская обувь'),
    (2, N'Женская обувь'),
    (3, N'Мужская обувь');
SET IDENTITY_INSERT dbo.Categories OFF;
GO

SET IDENTITY_INSERT dbo.Subcategories ON;
INSERT INTO dbo.Subcategories (SubcategoryId, CategoryId, SubcategoryName)
VALUES
    (1, 1, N'Кроссовки'),
    (2, 1, N'Сапоги'),
    (3, 1, N'Босоножки'),
    (4, 1, N'Туфли'),
    (5, 2, N'Сапоги'),
    (6, 2, N'Босоножки'),
    (7, 2, N'Туфли'),
    (8, 2, N'Кроссовки'),
    (9, 3, N'Кроссовки'),
    (10, 3, N'Туфли'),
    (11, 3, N'Ботинки');
SET IDENTITY_INSERT dbo.Subcategories OFF;
GO

SET IDENTITY_INSERT dbo.Manufacturers ON;
INSERT INTO dbo.Manufacturers (ManufacturerId, ManufacturerName)
VALUES
    (1, N'Малыш-Спорт'),
    (2, N'Топ-Топ'),
    (3, N'Лапушка'),
    (4, N'Тёплые ножки'),
    (5, N'Северята'),
    (6, N'Весна'),
    (7, N'Здоровый шаг'),
    (8, N'Карапуз'),
    (9, N'Маленький франт'),
    (10, N'Барбари'),
    (11, N'Твой комфорт'),
    (12, N'Стиль и комфорт'),
    (13, N'Кожевенные традиции'),
    (14, N'Модный силуэт'),
    (15, N'Азимут'),
    (16, N'Берестов');
SET IDENTITY_INSERT dbo.Manufacturers OFF;
GO

SET IDENTITY_INSERT dbo.Products ON;
INSERT INTO dbo.Products (ProductId, ProductName, SubcategoryId, ManufacturerId, Description, Composition, Price, ImageFileName)
VALUES
    (1, N'Кроссовки детские «Звёздочка» экокожа', 1, 1, N'Кроссовки детские «Звёздочка» экокожа. Производитель: ООО «Малыш-Спорт», г. Смоленск', N'Верх — экокожа (полиуретан на хлопковой основе), подкладка — хлопок 100%, подошва — ПВХ', 2190.00, N'IMG_KS_195217.png'),
    (2, N'Кроссовки детские «Гонщик» экокожа', 1, 2, N'Кроссовки детские «Гонщик» экокожа. Производитель: Фабрика «Топ-Топ», г. Киров', N'Верх — экокожа (микрофибра), подкладка — текстиль сетчатый (полиэстер), подошва — термопластичная резина (ТЭП)', 2490.00, N'IMG_KS_195213.png'),
    (3, N'Кроссовки детские «Радуга» экокожа перфорированная', 1, 3, N'Кроссовки детские «Радуга» экокожа перфорированная. Производитель: ИП Смирнова Л.В. (бренд «Лапушка»), г. Вологда', N'Верх — экокожа перфорированная, вставки — нейлон, стелька — ортопедическая с латексной подушкой, подошва — ЭВА', 1990.00, N'IMG_KS_195222.png'),
    (4, N'Сапожки детские «Снежинка» зимние на меху', 2, 4, N'Сапожки детские «Снежинка» зимние на меху. Производитель: ООО «Тёплые ножки», г. Новосибирск', N'Верх — экокожа морозостойкая, утеплитель — искусственный мех (акрил 70%, полиэстер 30%), подкладка — флис, подошва — термоэластопласт (ТЭП)', 3490.00, N'IMG_KB_185501.png'),
    (5, N'Сапожки детские «Медвежонок» демисезонные непромокаемые', 2, 5, N'Сапожки детские «Медвежонок» демисезонные непромокаемые. Производитель: Компания «Северята», г. Архангельск', N'Верх — плащёвая ткань с водоотталкивающей пропиткой (полиэстер 100%), отделка — экокожа, подкладка — микрофибра, мембрана — AirTex, подошва — резина', 3190.00, N'IMG_KB_164816.png'),
    (6, N'Сапожки детские «Принцесса» кожаные', 2, 6, N'Сапожки детские «Принцесса» кожаные. Производитель: Мастерская «Весна», г. Тула', N'Верх — натуральная кожа (КРС), подкладка — шерсть натуральная (70%), байка (30%), стелька — войлочная, подошва — полиуретан', 4290.00, N'IMG_KB_164811.png'),
    (7, N'Сандалии детские «Пчёлка» ортопедические летние', 3, 7, N'Сандалии детские «Пчёлка» ортопедические летние. Производитель: ООО «Здоровый шаг», г. Воронеж', N'Верх — нубук натуральный, подкладка — кожа растительного дубления, стелька — анатомическая с супинатором (латекс + пробка), подошва — каучук', 2790.00, N'IMG_KSd_195207.png'),
    (8, N'Сандалии детские «Морячок» текстильные с фиксатором', 3, 8, N'Сандалии детские «Морячок» текстильные с фиксатором. Производитель: ИП Кузнецов А.Д. (бренд «Карапуз»), г. Краснодар', N'Верх — джинсовая ткань (хлопок 100%), окантовка — искусственная кожа, подкладка — хлопок, подошва — ЭВА лёгкая', 1690.00, N'IMG_KSd_185508.png'),
    (9, N'Туфли детские «Бантик» лаковые праздничные', 4, 9, N'Туфли детские «Бантик» лаковые праздничные. Производитель: Дом обуви «Маленький франт», г. Москва', N'Верх — искусственная лаковая кожа (ПВХ), носок усиленный — термопластичный полиуретан, подкладка — кожа искусственная дышащая, стелька — анатомическая с амортизацией, подошва — полиуретан', 2390.00, N'IMG_KSho_185512.png'),
    (10, N'Сапоги зимние натуральная кожа', 5, 10, N'Сапоги женские зимние, нескользящая, устойчивая подошва, натуральный мех. Производитель: Дом обуви «Барбари», г. Новороссийск', N'Верх — натуральная кожа, подкладка — евромех, натуральный мех, текстильный утеплитель, подошва — резина', 25000.00, N'IMG_WB_170905.png'),
    (11, N'Сапоги осенние натуральная кожа', 5, 10, N'Сапоги женские демисезонные из высококачественной натуральной кожи. Производитель: Дом обуви «Барбари», г. Новороссийск', N'Верх — натуральная кожа, подкладка — текстильный утеплитель, стелька — текстиль, подошва — ТПР', 15000.00, N'IMG_WB_170859.png'),
    (12, N'Сапоги трубы демисезонные замшевые', 5, 11, N'Сапоги женские демисезонные замшевые. Производитель: ОАО «Твой комфорт», г. Ярославль', N'Верх — натуральная замша, утепленные, тракторная подошва, стелька — байка, подошва — резина', 17000.00, N'IMG_WB_170906.png'),
    (13, N'Босоножки «Песчаный берег» коричневые', 6, 12, N'Коричневая кожаная модель с открытым носком, боковой пряжкой и закрытым каблуком. Производитель: ИП «Стиль и комфорт», г. Санкт-Петербург', N'Верх — 100% козья кожа, подкладка — 100% кожа; подошва: 100% кожа', 7500.00, N'IMG_WSd_174332.png'),
    (14, N'Женские босоножки «Черный кофе» со скульптурным каблуком', 6, 13, N'Открытый носок и ремешок со сборной пряжкой, низкий каблук и резиновая подошва гарантируют комфорт. Производитель: ЗАО «Кожевенные традиции», г. Вятка', N'Верх — кожа собственного производств, подкладка — кожа; подошва: резина', 5600.00, N'IMG_WSd_185156.png'),
    (15, N'Босоножки женские «Летний бриз»', 6, 14, N'Босоножки женские кожаные белые, регулируемый ремешок, закрытый каблук и кожаная подошва. Производитель: ООО «Модный силуэт», г. Кострома', N'Верх — натуральная кожа, подкладка — натуральная кожа, подошва — кожа', 7130.00, N'IMG_WSd_185551.png'),
    (16, N'Демисезонные туфли натуральная кожа', 7, 14, N'Комфортные лаконичные лодочки, классический дизайна с современными акцентами. Производитель: ООО «Модный силуэт», г. Кострома', N'Верх — натуральная овечья кожа, подкладка и стелька — натуральная овечья кожа, подошва — резина', 12340.00, N'IMG_WSho_174409.png'),
    (17, N'Туфли женские натуральная кожа с металлическими вставками', 7, 13, N'Стильные туфли для весеннего и летнего сезона. Производитель: ЗАО «Кожевенные традиции», г. Вятка', N'Верх — натуральная телячьей кожа, металлическая пряжка, подкладка и стелька— натуральная овечья кожа, подошва — резина', 7757.00, N'IMG_WSho_185202.png'),
    (18, N'Туфли классические лодочки натуральная кожа', 7, 12, N'Модель из натуральной кожи, классический острый носок и изящная шпилька. Производитель: ИП «Стиль и комфорт», г. Санкт-Петербург', N'Верх — натуральная кожа, подкладка и стелька — натуральная кожа, подошва — тунит', 7550.00, N'IMG_WSho_185545.png'),
    (19, N'Кроссовки белые с оранжевым и красным', 8, 2, N'Многослойный верх из кожи и текстиля. Производитель: Фабрика «Топ-Топ», г. Киров', N'Верх — 70% кожа, 30% текстиль, подкладка — текстиль, подошва — резина', 9450.00, N'IMG_WS_174110.png'),
    (20, N'Кроссовки летние кожаные', 8, 2, N'Уверенность на каждом шагу. Материал обеспечивает долговечность и комфорт при носке. Производитель: Фабрика «Топ-Топ», г. Киров', N'Верх — 87% кожа, 11% текстиль, 2% синтетика; подкладка: 100% текстиль; подошва: резина, пластик', 8565.00, N'IMG_WS_185528.png'),
    (21, N'Кроссовки кожаные', 8, 12, N'Кроссовки женские из натуральной кожи. Производитель: ИП «Стиль и комфорт», г. Санкт-Петербург', N'Верх — натуральная кожа, подкладка — кожа, подошва — полиуретан', 8765.00, N'IMG_WS_185535.png'),
    (22, N'Кроссовки «Стиль и комфорт»', 8, 12, N'Кроссовки женские из натуральной кожи и синтетических материалов, сетчатые вставки. Производитель: ИП «Стиль и комфорт», г. Санкт-Петербург', N'Верх — 70% кожа, 20% полиамид, 10% полиуретан; подкладка — текстиль, подошва — ТПУ', 7795.00, N'IMG_WS_185538.png'),
    (23, N'Кроссовки для бега «Драйв»', 9, 15, N'Сочетание стиля, комфорта и современных технологий. Производитель: Фабрика «Азимут», г. Санкт-Петербург', N'Верх — сетка, подкладка — текстиль, подошва — резина', 6550.00, N'IMG_MS_185531.png'),
    (24, N'Кроссовки «Азимут Бег»', 9, 15, N'Универсальный выбор для повседневного использования. Производитель: Фабрика «Азимут», г. Санкт-Петербург', N'Верх — 6% кожа, 29% текстиль, 15% полимерные материалы; подкладка — 100% текстиль; подошва — полимерные материалы, резина', 7890.00, N'IMG_MS_185532.png'),
    (25, N'Кроссовки', 9, 2, N'Кроссовки для мужчин, идеальное сочетание стиля и комфорта. Производитель: Фабрика «Топ-Топ», г. Киров', N'Верх — 56% кожа, 29% текстиль, 15% полимерные материалы; подкладка — 100% текстиль; подошва — полимерные материалы, резина', 9567.00, N'IMG_MS_185533.png'),
    (26, N'Черные туфли в классическом стиле — база для деловых образов', 10, 10, N'Модель выполнена из натуральной кожи, на резиновой подошве. Производитель: Дом обуви «Барбари», г. Новороссийск', N'Верх — натуральная кожа, подкладка — текстиль, стелька — натуральная кожа, подошва — резина', 24569.00, N'IMG_MSho_190514.png'),
    (27, N'Туфли мужские светлые классика демисезонные', 10, 16, N'Туфли на низком каблуке кожаные', N'Верх — натуральная кожа, подкладка — текстиль, стелька — натуральная кожа, подошва — ТЭП', 10155.00, N'IMG_MSho_190518.png'),
    (28, N'Туфли из натуральной кожи', 10, 16, N'Модель выполнена из натуральной кожи, на резиновой подошве, поддеживает классический и деловой стиль образов. Производитель: Дом обуви «Берестов», г. Москва', N'Верх — натуральная кожа, подкладка — натуральная кожа, стелька — натуральная кожа, подошва — резина', 25625.00, N'IMG_MSho_191612.png'),
    (29, N'Ботинки мужские демисезонные', 11, 10, N'Ботинки из натуральной кожи темно-коричневого и черного цвета на шнурках. Производитель: Дом обуви «Берестов», г. Москва', N'Верх — натуральная кожа, подкладка — текстиль, подошва — искусственный материал', 21500.00, N'IMG_MB_174349.png'),
    (30, N'Ботинки черные из натуральной кожи', 11, 13, N'Ботинки представляют баланс традиций и современности. Выполнены из натуральной кожи насыщенного черного цвета. Производитель: ЗАО «Кожевенные традиции», г. Вятка', N'Верх — натуральная кожа, подкладка — ворсин, стелька — ворсин, подошва — тунит', 14567.00, N'IMG_MB_191200.png'),
    (31, N'Ботинки зимние классические', 11, 10, N'Выбор на каждый день — натуральная кожа, натуральный мех. Производитель: Дом обуви «Барбари», г. Новороссийск', N'Верх — натуральная кожа, подкладка — натуральный мех, стелька — натуральный мех, подошва — ТЭП', 15670.00, N'IMG_MB_191205.png');
SET IDENTITY_INSERT dbo.Products OFF;
GO

SET IDENTITY_INSERT dbo.Sizes ON;
INSERT INTO dbo.Sizes (SizeId, SizeValue)
VALUES
    (1, 18),
    (2, 19),
    (3, 20),
    (4, 21),
    (5, 22),
    (6, 23),
    (7, 24),
    (8, 25),
    (9, 26),
    (10, 27),
    (11, 28),
    (12, 29),
    (13, 30),
    (14, 31),
    (15, 32),
    (16, 33),
    (17, 34),
    (18, 35),
    (19, 36),
    (20, 36.5),
    (21, 37),
    (22, 37.5),
    (23, 38),
    (24, 38.5),
    (25, 39),
    (26, 39.5),
    (27, 40),
    (28, 40.5),
    (29, 41),
    (30, 41.5),
    (31, 42),
    (32, 42.5),
    (33, 43),
    (34, 44),
    (35, 45);
SET IDENTITY_INSERT dbo.Sizes OFF;
GO

SET IDENTITY_INSERT dbo.StockItems ON;
INSERT INTO dbo.StockItems (StockItemId, ProductId, SizeId, Quantity)
VALUES
    (1, 1, 3, 20),
    (2, 1, 4, 20),
    (3, 1, 5, 20),
    (4, 1, 6, 20),
    (5, 1, 7, 20),
    (6, 1, 8, 20),
    (7, 2, 16, 2),
    (8, 2, 17, 2),
    (9, 3, 2, 30),
    (10, 3, 3, 30),
    (11, 4, 2, 15),
    (12, 4, 3, 15),
    (13, 5, 4, 5),
    (14, 5, 5, 5),
    (15, 5, 6, 5),
    (16, 6, 1, 4),
    (17, 6, 2, 4),
    (18, 6, 3, 4),
    (19, 7, 4, 4),
    (20, 7, 5, 4),
    (21, 7, 6, 4),
    (22, 7, 7, 4),
    (23, 8, 10, 7),
    (24, 8, 11, 7),
    (25, 8, 12, 7),
    (26, 8, 13, 7),
    (27, 9, 1, 7),
    (28, 9, 2, 7),
    (29, 9, 3, 7),
    (30, 10, 19, 12),
    (31, 10, 21, 12),
    (32, 11, 25, 2),
    (33, 11, 27, 2),
    (34, 12, 21, 5),
    (35, 12, 25, 5),
    (36, 12, 27, 5),
    (37, 13, 19, 10),
    (38, 13, 21, 10),
    (39, 13, 23, 10),
    (40, 13, 25, 10),
    (41, 13, 27, 10),
    (42, 14, 18, 3),
    (43, 15, 21, 23),
    (44, 15, 25, 23),
    (45, 15, 27, 23),
    (46, 16, 19, 25),
    (47, 16, 21, 25),
    (48, 16, 23, 25),
    (49, 17, 19, 4),
    (50, 17, 23, 4),
    (51, 17, 25, 4),
    (52, 17, 27, 4),
    (53, 18, 18, 9),
    (54, 18, 23, 9),
    (55, 19, 18, 2),
    (56, 19, 19, 2),
    (57, 20, 21, 5),
    (58, 20, 22, 5),
    (59, 20, 23, 5),
    (60, 20, 24, 5),
    (61, 21, 18, 16),
    (62, 21, 19, 16),
    (63, 21, 23, 16),
    (64, 21, 25, 16),
    (65, 22, 18, 3),
    (66, 22, 23, 3),
    (67, 23, 30, 18),
    (68, 23, 31, 18),
    (69, 23, 32, 18),
    (70, 23, 33, 18),
    (71, 24, 23, 50),
    (72, 24, 24, 50),
    (73, 24, 25, 50),
    (74, 24, 26, 50),
    (75, 24, 27, 50),
    (76, 24, 29, 50),
    (77, 25, 29, 3),
    (78, 25, 31, 3),
    (79, 25, 34, 3),
    (80, 26, 27, 23),
    (81, 26, 29, 23),
    (82, 26, 33, 23),
    (83, 27, 31, 15),
    (84, 27, 33, 15),
    (85, 27, 34, 15),
    (86, 28, 34, 3),
    (87, 29, 29, 1),
    (88, 29, 31, 1),
    (89, 30, 31, 20),
    (90, 30, 33, 20),
    (91, 31, 29, 30),
    (92, 31, 31, 30);
SET IDENTITY_INSERT dbo.StockItems OFF;
GO

SET IDENTITY_INSERT dbo.Orders ON;
INSERT INTO dbo.Orders (OrderId, OrderDate, UserId)
VALUES
    (1, '20260402', 3),
    (2, '20260405', 17),
    (3, '20260408', 7),
    (4, '20260412', 15),
    (5, '20260418', 12),
    (6, '20260422', 9),
    (7, '20260425', 14),
    (8, '20260428', 20),
    (9, '20260505', 5),
    (10, '20260508', 17);
SET IDENTITY_INSERT dbo.Orders OFF;
GO

SET IDENTITY_INSERT dbo.OrderItems ON;
INSERT INTO dbo.OrderItems (OrderItemId, OrderId, StockItemId, Quantity, UnitPrice)
VALUES
    (1, 1, 1, 1, 2190.00),
    (2, 1, 20, 1, 2790.00),
    (3, 2, 30, 1, 25000.00),
    (4, 2, 39, 1, 7500.00),
    (5, 3, 34, 1, 17000.00),
    (6, 3, 57, 1, 8565.00),
    (7, 3, 65, 1, 7795.00),
    (8, 4, 50, 1, 7757.00),
    (9, 4, 48, 1, 12340.00),
    (10, 4, 44, 1, 7130.00),
    (11, 4, 62, 1, 8765.00),
    (12, 4, 32, 1, 15000.00),
    (13, 5, 77, 1, 9567.00),
    (14, 5, 87, 1, 21500.00),
    (15, 5, 73, 1, 7890.00),
    (16, 6, 80, 1, 24569.00),
    (17, 6, 89, 1, 14567.00),
    (18, 6, 91, 1, 15670.00),
    (19, 7, 16, 1, 4290.00),
    (20, 7, 2, 2, 2190.00),
    (21, 7, 24, 1, 1690.00),
    (22, 8, 86, 1, 25625.00),
    (23, 8, 75, 3, 7890.00),
    (24, 8, 70, 2, 6550.00),
    (25, 9, 7, 1, 2490.00),
    (26, 9, 14, 2, 3190.00),
    (27, 10, 53, 1, 7550.00),
    (28, 10, 43, 1, 7130.00),
    (29, 10, 46, 1, 12340.00),
    (30, 10, 61, 2, 8765.00);
SET IDENTITY_INSERT dbo.OrderItems OFF;
GO

PRINT N'База данных ChudoObuv создана и заполнена.';
GO

SET NOEXEC OFF;
GO
