-- Creates the LimousineApp database and its empty tables for SQL Server.
-- Run it once, for example:
--   sqlcmd -S "(localdb)\MSSQLLocalDB" -i database/schema.sql

SET QUOTED_IDENTIFIER ON;
GO

IF DB_ID(N'LimousineApp') IS NULL
    CREATE DATABASE [LimousineApp];
GO

USE [LimousineApp];
GO

CREATE TABLE [AspNetRoles] (
    [Id] nvarchar(450) NOT NULL,
    [Name] nvarchar(256) NULL,
    [NormalizedName] nvarchar(256) NULL,
    [ConcurrencyStamp] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetRoles] PRIMARY KEY ([Id])
);
GO


CREATE TABLE [AspNetUsers] (
    [Id] nvarchar(450) NOT NULL,
    [UserName] nvarchar(256) NULL,
    [NormalizedUserName] nvarchar(256) NULL,
    [Email] nvarchar(256) NULL,
    [NormalizedEmail] nvarchar(256) NULL,
    [EmailConfirmed] bit NOT NULL,
    [PasswordHash] nvarchar(max) NULL,
    [SecurityStamp] nvarchar(max) NULL,
    [ConcurrencyStamp] nvarchar(max) NULL,
    [PhoneNumber] nvarchar(max) NULL,
    [PhoneNumberConfirmed] bit NOT NULL,
    [TwoFactorEnabled] bit NOT NULL,
    [LockoutEnd] datetimeoffset NULL,
    [LockoutEnabled] bit NOT NULL,
    [AccessFailedCount] int NOT NULL,
    CONSTRAINT [PK_AspNetUsers] PRIMARY KEY ([Id])
);
GO


CREATE TABLE [Limousine] (
    [LimousineId] int NOT NULL IDENTITY,
    [Make] varchar(50) NOT NULL,
    [Model] varchar(50) NOT NULL,
    [Year] int NOT NULL,
    [Color] varchar(30) NULL,
    [LicensePlate] varchar(20) NOT NULL,
    [SeatingCapacity] int NULL,
    [Amenities] varchar(255) NULL,
    [InsuranceDetails] varchar(255) NULL,
    [DriverName] varchar(100) NULL,
    [DriverContact] varchar(50) NULL,
    [MaintenanceStatus] varchar(50) NULL,
    [LastMaintenanceDate] date NULL,
    [PurchaseDate] date NULL,
    [PurchasePrice] decimal(12,2) NULL,
    [CurrentValue] decimal(12,2) NULL,
    [IsAvailable] bit NULL DEFAULT CAST(1 AS bit),
    CONSTRAINT [PK__Limousin__B61116B9ED5DABC7] PRIMARY KEY ([LimousineId])
);
GO


CREATE TABLE [MaintenanceType] (
    [MaintenanceTypeId] int NOT NULL IDENTITY,
    [Name] varchar(100) NOT NULL,
    [Description] varchar(255) NULL,
    CONSTRAINT [PK__Maintena__C1017E8B0A985CBB] PRIMARY KEY ([MaintenanceTypeId])
);
GO


CREATE TABLE [PaymentMethod] (
    [PaymentMethodId] int NOT NULL IDENTITY,
    [Name] varchar(50) NOT NULL,
    [Description] varchar(255) NULL,
    CONSTRAINT [PK__PaymentM__DC31C1D353C7227D] PRIMARY KEY ([PaymentMethodId])
);
GO


CREATE TABLE [ServiceRate] (
    [ServiceRateId] int NOT NULL IDENTITY,
    [ServiceType] varchar(100) NOT NULL,
    [HourlyRate] decimal(10,2) NOT NULL,
    CONSTRAINT [PK__ServiceR__B169778994D4BD83] PRIMARY KEY ([ServiceRateId])
);
GO


CREATE TABLE [State] (
    [StateId] int NOT NULL IDENTITY,
    [StateCode] char(2) NOT NULL,
    [StateName] varchar(50) NOT NULL,
    CONSTRAINT [PK__State__C3BA3B3A6A46F7DA] PRIMARY KEY ([StateId])
);
GO


CREATE TABLE [AspNetRoleClaims] (
    [Id] int NOT NULL IDENTITY,
    [RoleId] nvarchar(450) NOT NULL,
    [ClaimType] nvarchar(max) NULL,
    [ClaimValue] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetRoleClaims] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_AspNetRoleClaims_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE
);
GO


CREATE TABLE [AspNetUserClaims] (
    [Id] int NOT NULL IDENTITY,
    [UserId] nvarchar(450) NOT NULL,
    [ClaimType] nvarchar(max) NULL,
    [ClaimValue] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetUserClaims] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_AspNetUserClaims_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
);
GO


CREATE TABLE [AspNetUserLogins] (
    [LoginProvider] nvarchar(450) NOT NULL,
    [ProviderKey] nvarchar(450) NOT NULL,
    [ProviderDisplayName] nvarchar(max) NULL,
    [UserId] nvarchar(450) NOT NULL,
    CONSTRAINT [PK_AspNetUserLogins] PRIMARY KEY ([LoginProvider], [ProviderKey]),
    CONSTRAINT [FK_AspNetUserLogins_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
);
GO


CREATE TABLE [AspNetUserRoles] (
    [UserId] nvarchar(450) NOT NULL,
    [RoleId] nvarchar(450) NOT NULL,
    CONSTRAINT [PK_AspNetUserRoles] PRIMARY KEY ([UserId], [RoleId]),
    CONSTRAINT [FK_AspNetUserRoles_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_AspNetUserRoles_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
);
GO


CREATE TABLE [AspNetUserTokens] (
    [UserId] nvarchar(450) NOT NULL,
    [LoginProvider] nvarchar(450) NOT NULL,
    [Name] nvarchar(450) NOT NULL,
    [Value] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetUserTokens] PRIMARY KEY ([UserId], [LoginProvider], [Name]),
    CONSTRAINT [FK_AspNetUserTokens_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
);
GO


CREATE TABLE [Servicing] (
    [ServicingId] int NOT NULL IDENTITY,
    [LimousineId] int NOT NULL,
    [MaintenanceTypeId] int NULL,
    [Date] date NOT NULL,
    CONSTRAINT [PK__Servicin__9EF4B67C8238ABCF] PRIMARY KEY ([ServicingId]),
    CONSTRAINT [FK__Servicing__Limou__412EB0B6] FOREIGN KEY ([LimousineId]) REFERENCES [Limousine] ([LimousineId]),
    CONSTRAINT [FK__Servicing__Maint__4222D4EF] FOREIGN KEY ([MaintenanceTypeId]) REFERENCES [MaintenanceType] ([MaintenanceTypeId])
);
GO


CREATE TABLE [Customer] (
    [CustomerId] int NOT NULL IDENTITY,
    [Name] varchar(100) NOT NULL,
    [AddressLine1] varchar(150) NULL,
    [AddressLine2] varchar(150) NULL,
    [City] varchar(50) NULL,
    [StateId] int NULL,
    [ZipCode] varchar(10) NULL,
    [Phone] varchar(20) NULL,
    [Description] varchar(255) NULL,
    [OtherDetails] varchar(255) NULL,
    CONSTRAINT [PK__Customer__A4AE64D8856AD144] PRIMARY KEY ([CustomerId]),
    CONSTRAINT [FK__Customer__StateI__300424B4] FOREIGN KEY ([StateId]) REFERENCES [State] ([StateId])
);
GO


CREATE TABLE [Driver] (
    [DriverId] int NOT NULL IDENTITY,
    [Name] varchar(100) NOT NULL,
    [AddressLine1] varchar(150) NULL,
    [AddressLine2] varchar(150) NULL,
    [City] varchar(50) NULL,
    [StateId] int NULL,
    [ZipCode] varchar(10) NULL,
    [Phone] varchar(20) NULL,
    [OtherDetails] varchar(255) NULL,
    CONSTRAINT [PK__Driver__F1B1CD04AFB516D9] PRIMARY KEY ([DriverId]),
    CONSTRAINT [FK__Driver__StateId__32E0915F] FOREIGN KEY ([StateId]) REFERENCES [State] ([StateId])
);
GO


CREATE TABLE [Account] (
    [AccountId] int NOT NULL IDENTITY,
    [CustomerId] int NOT NULL,
    [Name] varchar(100) NOT NULL,
    [Description] varchar(255) NULL,
    CONSTRAINT [PK__Account__349DA5A605A38BF6] PRIMARY KEY ([AccountId]),
    CONSTRAINT [FK__Account__Custome__35BCFE0A] FOREIGN KEY ([CustomerId]) REFERENCES [Customer] ([CustomerId])
);
GO


CREATE TABLE [Contract] (
    [ContractId] int NOT NULL IDENTITY,
    [CustomerId] int NOT NULL,
    [Name] varchar(100) NOT NULL,
    [Description] varchar(255) NULL,
    CONSTRAINT [PK__Contract__C90D3469F487DDC2] PRIMARY KEY ([ContractId]),
    CONSTRAINT [FK__Contract__Custom__38996AB5] FOREIGN KEY ([CustomerId]) REFERENCES [Customer] ([CustomerId])
);
GO


CREATE TABLE [Booking] (
    [BookingId] int NOT NULL IDENTITY,
    [LimousineId] int NOT NULL,
    [CustomerId] int NOT NULL,
    [DriverId] int NOT NULL,
    [ServiceRateId] int NULL,
    [Name] varchar(100) NULL,
    [Description] varchar(255) NULL,
    CONSTRAINT [PK__Booking__73951AED2CA13CEB] PRIMARY KEY ([BookingId]),
    CONSTRAINT [FK__Booking__Custome__3C69FB99] FOREIGN KEY ([CustomerId]) REFERENCES [Customer] ([CustomerId]),
    CONSTRAINT [FK__Booking__DriverI__3D5E1FD2] FOREIGN KEY ([DriverId]) REFERENCES [Driver] ([DriverId]),
    CONSTRAINT [FK__Booking__Limousi__3B75D760] FOREIGN KEY ([LimousineId]) REFERENCES [Limousine] ([LimousineId]),
    CONSTRAINT [FK__Booking__Service__3E52440B] FOREIGN KEY ([ServiceRateId]) REFERENCES [ServiceRate] ([ServiceRateId])
);
GO


CREATE TABLE [TransactionRecord] (
    [TransactionRecordId] int NOT NULL IDENTITY,
    [AccountId] int NOT NULL,
    [PaymentMethodId] int NULL,
    [Name] varchar(100) NULL,
    [Amount] decimal(12,2) NOT NULL,
    [Description] varchar(255) NULL,
    [OtherDetails] varchar(255) NULL,
    CONSTRAINT [PK__Transact__12783BA6E8B6BFD6] PRIMARY KEY ([TransactionRecordId]),
    CONSTRAINT [FK__Transacti__Accou__44FF419A] FOREIGN KEY ([AccountId]) REFERENCES [Account] ([AccountId]),
    CONSTRAINT [FK__Transacti__Payme__45F365D3] FOREIGN KEY ([PaymentMethodId]) REFERENCES [PaymentMethod] ([PaymentMethodId])
);
GO


CREATE TABLE [CustomerReview] (
    [CustomerReviewId] int NOT NULL IDENTITY,
    [CustomerId] int NOT NULL,
    [BookingId] int NOT NULL,
    [Rating] int NULL,
    [Comments] varchar(500) NULL,
    [ReviewDate] date NULL DEFAULT ((getdate())),
    CONSTRAINT [PK__Customer__CF42692F6D460AFA] PRIMARY KEY ([CustomerReviewId]),
    CONSTRAINT [CK_CustomerReview_Rating] CHECK ([Rating] >= 1 AND [Rating] <= 5),
    CONSTRAINT [FK__CustomerR__Booki__49C3F6B7] FOREIGN KEY ([BookingId]) REFERENCES [Booking] ([BookingId]),
    CONSTRAINT [FK__CustomerR__Custo__48CFD27E] FOREIGN KEY ([CustomerId]) REFERENCES [Customer] ([CustomerId])
);
GO


CREATE TABLE [ViewVehicleAvailability] (
    [ViewVehicleAvailabilityId] int NOT NULL IDENTITY,
    [BookingId] int NOT NULL,
    [AvailabilityDate] date NOT NULL,
    CONSTRAINT [PK__ViewVehi__41D1DC2381B0FD21] PRIMARY KEY ([ViewVehicleAvailabilityId]),
    CONSTRAINT [FK__ViewVehic__Booki__4E88ABD4] FOREIGN KEY ([BookingId]) REFERENCES [Booking] ([BookingId])
);
GO


CREATE INDEX [IX_Account_CustomerId] ON [Account] ([CustomerId]);
GO


CREATE INDEX [IX_AspNetRoleClaims_RoleId] ON [AspNetRoleClaims] ([RoleId]);
GO


CREATE UNIQUE INDEX [RoleNameIndex] ON [AspNetRoles] ([NormalizedName]) WHERE [NormalizedName] IS NOT NULL;
GO


CREATE INDEX [IX_AspNetUserClaims_UserId] ON [AspNetUserClaims] ([UserId]);
GO


CREATE INDEX [IX_AspNetUserLogins_UserId] ON [AspNetUserLogins] ([UserId]);
GO


CREATE INDEX [IX_AspNetUserRoles_RoleId] ON [AspNetUserRoles] ([RoleId]);
GO


CREATE INDEX [EmailIndex] ON [AspNetUsers] ([NormalizedEmail]);
GO


CREATE UNIQUE INDEX [UserNameIndex] ON [AspNetUsers] ([NormalizedUserName]) WHERE [NormalizedUserName] IS NOT NULL;
GO


CREATE INDEX [IX_Booking_CustomerId] ON [Booking] ([CustomerId]);
GO


CREATE INDEX [IX_Booking_DriverId] ON [Booking] ([DriverId]);
GO


CREATE INDEX [IX_Booking_LimousineId] ON [Booking] ([LimousineId]);
GO


CREATE INDEX [IX_Booking_ServiceRateId] ON [Booking] ([ServiceRateId]);
GO


CREATE INDEX [IX_Contract_CustomerId] ON [Contract] ([CustomerId]);
GO


CREATE INDEX [IX_Customer_StateId] ON [Customer] ([StateId]);
GO


CREATE INDEX [IX_CustomerReview_BookingId] ON [CustomerReview] ([BookingId]);
GO


CREATE INDEX [IX_CustomerReview_CustomerId] ON [CustomerReview] ([CustomerId]);
GO


CREATE INDEX [IX_Driver_StateId] ON [Driver] ([StateId]);
GO


CREATE INDEX [IX_Servicing_LimousineId] ON [Servicing] ([LimousineId]);
GO


CREATE INDEX [IX_Servicing_MaintenanceTypeId] ON [Servicing] ([MaintenanceTypeId]);
GO


CREATE UNIQUE INDEX [UQ__State__D515E98A4C017740] ON [State] ([StateCode]);
GO


CREATE INDEX [IX_TransactionRecord_AccountId] ON [TransactionRecord] ([AccountId]);
GO


CREATE INDEX [IX_TransactionRecord_PaymentMethodId] ON [TransactionRecord] ([PaymentMethodId]);
GO


CREATE INDEX [IX_ViewVehicleAvailability_BookingId] ON [ViewVehicleAvailability] ([BookingId]);
GO
