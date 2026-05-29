-- =============================================
-- Практическая работа №19
-- Создание базы данных "Цветочный магазин" (FLOWER_SHOP)
-- =============================================

-- Создание базы данных
CREATE DATABASE FLOWER_SHOP;
GO

USE FLOWER_SHOP;
GO

-- =============================================
-- Таблица "Клиенты" (Customers / USERS)
-- =============================================
CREATE TABLE [dbo].[USERS]
(
    [ID_USER]    INT IDENTITY (1,1) NOT NULL,
    [SURNAME]    NVARCHAR(50)  NOT NULL,   -- Фамилия
    [NAME]       NVARCHAR(50)  NOT NULL,   -- Имя
    [PATRONYMIC] NVARCHAR(50)  NULL,       -- Отчество
    [PHONE]      NVARCHAR(24)  NULL,       -- Телефон
    [EMAIL]      NVARCHAR(50)  NULL,       -- E-mail
    [URL]        NVARCHAR(100) NULL,       -- URL
    [STATUS]     NVARCHAR(30)  NULL,       -- Статус
    CONSTRAINT [PK_USERS] PRIMARY KEY ([ID_USER])
);
GO

-- =============================================
-- Таблица "Каталог / Группы цветов" (CATALOGS)
-- =============================================
CREATE TABLE [dbo].[CATALOGS]
(
    [ID_CATALOG] INT IDENTITY (1,1) NOT NULL,
    [NAME]       NVARCHAR(100) NOT NULL,   -- Наименование группы цветов
    CONSTRAINT [PK_CATALOGS] PRIMARY KEY ([ID_CATALOG])
);
GO

-- =============================================
-- Таблица "Товары / Цветы" (PRODUCTS)
-- =============================================
CREATE TABLE [dbo].[PRODUCTS]
(
    [ID_PRODUCT]  INT IDENTITY (1,1) NOT NULL,
    [NAME]        NVARCHAR(100)  NOT NULL,   -- Наименование цветка
    [DESCRIPTION] NVARCHAR(255)  NULL,       -- Описание
    [PRICE]       DECIMAL(10,2)  NOT NULL,   -- Цена
    [RATING]      DECIMAL(2,1)   NULL,       -- Оценка
    [ID_CATALOG]  INT            NOT NULL,   -- Код товарной группы
    CONSTRAINT [PK_PRODUCTS] PRIMARY KEY ([ID_PRODUCT]),
    CONSTRAINT [FK_PRODUCTS_CATALOGS] FOREIGN KEY ([ID_CATALOG])
        REFERENCES [CATALOGS]([ID_CATALOG])
);
GO

-- =============================================
-- Таблица "Сотрудники" (EMPLOYEES)
-- =============================================
CREATE TABLE [dbo].[EMPLOYEES]
(
    [ID_EMPLOYEE] INT IDENTITY (1,1) NOT NULL,
    [SURNAME]     NVARCHAR(50) NOT NULL,   -- Фамилия
    [NAME]        NVARCHAR(50) NOT NULL,   -- Имя
    [POST]        NVARCHAR(50) NULL,       -- Должность
    CONSTRAINT [PK_EMPLOYEES] PRIMARY KEY ([ID_EMPLOYEE])
);
GO

-- =============================================
-- Таблица "Заказы" (ORDERS)
-- =============================================
CREATE TABLE [dbo].[ORDERS]
(
    [ID_ORDER]    INT IDENTITY (1,1) NOT NULL,
    [NUMBER]      INT          NOT NULL,   -- Количество
    [ORDERTIME]   DATETIME     NULL,       -- Дата заказа
    [ID_PRODUCT]  INT          NOT NULL,   -- Код товара
    [ID_USER]     INT          NOT NULL,   -- Код пользователя
    [ID_EMPLOYEE] INT          NOT NULL,   -- Код сотрудника
    CONSTRAINT [PK_ORDERS] PRIMARY KEY ([ID_ORDER]),
    CONSTRAINT [FK_ORDERS_PRODUCTS]  FOREIGN KEY ([ID_PRODUCT])  REFERENCES [PRODUCTS]([ID_PRODUCT]),
    CONSTRAINT [FK_ORDERS_USERS]     FOREIGN KEY ([ID_USER])     REFERENCES [USERS]([ID_USER]),
    CONSTRAINT [FK_ORDERS_EMPLOYEES] FOREIGN KEY ([ID_EMPLOYEE]) REFERENCES [EMPLOYEES]([ID_EMPLOYEE])
);
GO

-- =============================================
-- Заполнение таблиц тестовыми данными
-- =============================================
INSERT INTO [dbo].[CATALOGS] ([NAME]) VALUES
    (N'Розы'),
    (N'Тюльпаны'),
    (N'Хризантемы'),
    (N'Букеты'),
    (N'Комнатные растения');
GO

INSERT INTO [dbo].[USERS] ([SURNAME],[NAME],[PATRONYMIC],[PHONE],[EMAIL],[URL],[STATUS]) VALUES
    (N'Иванов',  N'Иван',   N'Иванович',   N'+7 900 111-22-33', N'ivanov@mail.ru',  N'http://ivanov.ru',  N'Активен'),
    (N'Петрова', N'Мария',  N'Сергеевна',  N'+7 900 222-33-44', N'petrova@mail.ru', N'http://petrova.ru', N'Активен'),
    (N'Сидоров', N'Алексей',N'Петрович',   N'+7 900 333-44-55', N'sidorov@mail.ru', N'http://sidorov.ru', N'Заблокирован');
GO

INSERT INTO [dbo].[EMPLOYEES] ([SURNAME],[NAME],[POST]) VALUES
    (N'Кузнецов', N'Дмитрий', N'Флорист'),
    (N'Смирнова', N'Ольга',   N'Менеджер'),
    (N'Волков',   N'Андрей',  N'Курьер');
GO

INSERT INTO [dbo].[PRODUCTS] ([NAME],[DESCRIPTION],[PRICE],[RATING],[ID_CATALOG]) VALUES
    (N'Красная роза',     N'Свежая красная роза, 60 см',        150.00, 4.8, 1),
    (N'Белая роза',       N'Свежая белая роза, 50 см',          140.00, 4.7, 1),
    (N'Тюльпан желтый',   N'Голландский тюльпан',                90.00, 4.5, 2),
    (N'Хризантема белая', N'Кустовая хризантема',               120.00, 4.6, 3),
    (N'Букет «Нежность»', N'Букет из 15 роз и зелени',         1500.00, 5.0, 4),
    (N'Орхидея Фаленопсис',N'Комнатное растение в горшке',     1200.00, 4.9, 5);
GO

INSERT INTO [dbo].[ORDERS] ([NUMBER],[ORDERTIME],[ID_PRODUCT],[ID_USER],[ID_EMPLOYEE]) VALUES
    (5,  GETDATE(), 1, 1, 1),
    (3,  GETDATE(), 5, 2, 2),
    (1,  GETDATE(), 6, 3, 1),
    (10, GETDATE(), 3, 1, 3);
GO

-- =============================================
-- Представление ViewORDER (Листинг 7 из ПЗ №20)
-- содержит всю информацию о заказе + сумма заказа
-- =============================================
CREATE VIEW [dbo].[ViewORDER]
AS
SELECT
    PRODUCTS.NAME        AS PRODUCTSNAME,
    PRODUCTS.DESCRIPTION,
    PRODUCTS.PRICE,
    ORDERS.NUMBER,
    ORDERS.ORDERTIME,
    USERS.SURNAME        AS USERSURNAME,
    USERS.NAME           AS USERNAME,
    USERS.PATRONYMIC,
    USERS.PHONE,
    EMPLOYEES.SURNAME    AS EMPLOYEESURNAME,
    EMPLOYEES.POST,
    ORDERSUM = (PRODUCTS.PRICE * ORDERS.NUMBER)
FROM ORDERS
    INNER JOIN PRODUCTS  ON ORDERS.ID_PRODUCT  = PRODUCTS.ID_PRODUCT
    INNER JOIN EMPLOYEES ON ORDERS.ID_EMPLOYEE = EMPLOYEES.ID_EMPLOYEE
    INNER JOIN USERS     ON ORDERS.ID_USER     = USERS.ID_USER;
GO