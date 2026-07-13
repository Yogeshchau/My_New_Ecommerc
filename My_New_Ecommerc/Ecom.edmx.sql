
-- --------------------------------------------------
-- Entity Designer DDL Script for SQL Server 2005, 2008, 2012 and Azure
-- --------------------------------------------------
-- Date Created: 11/17/2025 16:24:06
-- Generated from EDMX file: C:\Users\Yogesh Chauhan\Desktop\Ecommerce_Project\My_New_Ecommerc\My_New_Ecommerc\Ecom.edmx
-- --------------------------------------------------

SET QUOTED_IDENTIFIER OFF;
GO
USE [Ecom];
GO
IF SCHEMA_ID(N'dbo') IS NULL EXECUTE(N'CREATE SCHEMA [dbo]');
GO

-- --------------------------------------------------
-- Dropping existing FOREIGN KEY constraints
-- --------------------------------------------------


-- --------------------------------------------------
-- Dropping existing tables
-- --------------------------------------------------

IF OBJECT_ID(N'[dbo].[Admin_Contact]', 'U') IS NOT NULL
    DROP TABLE [dbo].[Admin_Contact];
GO
IF OBJECT_ID(N'[dbo].[Admin_Details]', 'U') IS NOT NULL
    DROP TABLE [dbo].[Admin_Details];
GO
IF OBJECT_ID(N'[dbo].[Carts]', 'U') IS NOT NULL
    DROP TABLE [dbo].[Carts];
GO
IF OBJECT_ID(N'[dbo].[OrderSuccesses]', 'U') IS NOT NULL
    DROP TABLE [dbo].[OrderSuccesses];
GO
IF OBJECT_ID(N'[dbo].[Products]', 'U') IS NOT NULL
    DROP TABLE [dbo].[Products];
GO
IF OBJECT_ID(N'[dbo].[User_Contect]', 'U') IS NOT NULL
    DROP TABLE [dbo].[User_Contect];
GO
IF OBJECT_ID(N'[dbo].[UserDetails]', 'U') IS NOT NULL
    DROP TABLE [dbo].[UserDetails];
GO

-- --------------------------------------------------
-- Creating all tables
-- --------------------------------------------------

-- Creating table 'Products'
CREATE TABLE [dbo].[Products] (
    [ProductId] int IDENTITY(1,1) NOT NULL,
    [ProductName] varchar(100)  NULL,
    [ProductCompany] varchar(100)  NULL,
    [ProductDescriptioon] varchar(100)  NULL,
    [ProductColour] varchar(50)  NULL,
    [ProductPostedDate] varchar(100)  NULL,
    [ProductQuentity] varchar(100)  NULL,
    [ImageName] varchar(100)  NULL,
    [ProductPrice] varchar(50)  NULL
);
GO

-- Creating table 'Carts'
CREATE TABLE [dbo].[Carts] (
    [id] int IDENTITY(1,1) NOT NULL,
    [ProductId] int  NULL,
    [UserId] int  NULL
);
GO

-- Creating table 'User_Contect'
CREATE TABLE [dbo].[User_Contect] (
    [Id] int IDENTITY(1,1) NOT NULL,
    [Name] nvarchar(100)  NULL,
    [Message] nvarchar(500)  NULL,
    [Email] nvarchar(100)  NULL
);
GO

-- Creating table 'Admin_Details'
CREATE TABLE [dbo].[Admin_Details] (
    [AdminId] int IDENTITY(1,1) NOT NULL,
    [Name] varchar(100)  NULL,
    [Email] varchar(100)  NULL,
    [Password] varchar(100)  NULL,
    [Address] varchar(255)  NULL,
    [Pincode] varchar(100)  NULL,
    [PrimaryMobile] varchar(100)  NULL,
    [SecondaryMobile] varchar(100)  NULL
);
GO

-- Creating table 'Admin_Contact'
CREATE TABLE [dbo].[Admin_Contact] (
    [Id] int IDENTITY(1,1) NOT NULL,
    [Name] nvarchar(100)  NULL,
    [Message] nvarchar(500)  NULL,
    [Email] nvarchar(100)  NULL
);
GO

-- Creating table 'UserDetails'
CREATE TABLE [dbo].[UserDetails] (
    [UserId] int IDENTITY(1,1) NOT NULL,
    [RoleType] int  NULL,
    [Name] varchar(255)  NULL,
    [Email] varchar(255)  NULL,
    [Password] varchar(100)  NULL,
    [Address] varchar(255)  NULL,
    [Pincode] varchar(255)  NULL,
    [PrimaryMobile] varchar(255)  NULL,
    [SecondaryMobile] varchar(255)  NULL
);
GO

-- Creating table 'OrderSuccesses'
CREATE TABLE [dbo].[OrderSuccesses] (
    [ProductId] int  NOT NULL,
    [ProductName] nvarchar(255)  NULL,
    [ProductCompany] nvarchar(255)  NULL,
    [ProductDescriptioon] nvarchar(100)  NULL,
    [ProductColour] nvarchar(100)  NULL,
    [ProductPostedDate] nvarchar(50)  NULL,
    [ProductQuentity] nvarchar(50)  NULL,
    [ImageName] nvarchar(255)  NULL,
    [ProductPrice] nvarchar(50)  NULL,
    [UserId] int  NULL,
    [Name] nvarchar(255)  NULL,
    [Email] nvarchar(255)  NULL,
    [Password] nvarchar(255)  NULL,
    [Address] nvarchar(500)  NULL,
    [Pincode] nvarchar(20)  NULL,
    [PrimaryMobile] nvarchar(20)  NULL,
    [SecondaryMobile] nvarchar(20)  NULL
);
GO

-- --------------------------------------------------
-- Creating all PRIMARY KEY constraints
-- --------------------------------------------------

-- Creating primary key on [ProductId] in table 'Products'
ALTER TABLE [dbo].[Products]
ADD CONSTRAINT [PK_Products]
    PRIMARY KEY CLUSTERED ([ProductId] ASC);
GO

-- Creating primary key on [id] in table 'Carts'
ALTER TABLE [dbo].[Carts]
ADD CONSTRAINT [PK_Carts]
    PRIMARY KEY CLUSTERED ([id] ASC);
GO

-- Creating primary key on [Id] in table 'User_Contect'
ALTER TABLE [dbo].[User_Contect]
ADD CONSTRAINT [PK_User_Contect]
    PRIMARY KEY CLUSTERED ([Id] ASC);
GO

-- Creating primary key on [AdminId] in table 'Admin_Details'
ALTER TABLE [dbo].[Admin_Details]
ADD CONSTRAINT [PK_Admin_Details]
    PRIMARY KEY CLUSTERED ([AdminId] ASC);
GO

-- Creating primary key on [Id] in table 'Admin_Contact'
ALTER TABLE [dbo].[Admin_Contact]
ADD CONSTRAINT [PK_Admin_Contact]
    PRIMARY KEY CLUSTERED ([Id] ASC);
GO

-- Creating primary key on [UserId] in table 'UserDetails'
ALTER TABLE [dbo].[UserDetails]
ADD CONSTRAINT [PK_UserDetails]
    PRIMARY KEY CLUSTERED ([UserId] ASC);
GO

-- Creating primary key on [ProductId] in table 'OrderSuccesses'
ALTER TABLE [dbo].[OrderSuccesses]
ADD CONSTRAINT [PK_OrderSuccesses]
    PRIMARY KEY CLUSTERED ([ProductId] ASC);
GO

-- --------------------------------------------------
-- Creating all FOREIGN KEY constraints
-- --------------------------------------------------

-- --------------------------------------------------
-- Script has ended
-- --------------------------------------------------