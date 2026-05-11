IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [Brands] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_Brands] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [DiagnosticResults] (
    [Id] uniqueidentifier NOT NULL,
    [UserId] uniqueidentifier NOT NULL,
    [DeviceHash] nvarchar(max) NOT NULL,
    [AudioPath] nvarchar(max) NOT NULL,
    [Result] nvarchar(max) NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_DiagnosticResults] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [ServiceCenters] (
    [Id] uniqueidentifier NOT NULL,
    [Name] nvarchar(max) NOT NULL,
    [Address] nvarchar(max) NOT NULL,
    [Latitude] float NOT NULL,
    [Longitude] float NOT NULL,
    [Phone] nvarchar(max) NULL,
    CONSTRAINT [PK_ServiceCenters] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [Users] (
    [Id] uniqueidentifier NOT NULL,
    [FullName] nvarchar(max) NOT NULL,
    [Email] nvarchar(450) NOT NULL,
    [PasswordHash] nvarchar(max) NOT NULL,
    [PhoneNumber] nvarchar(max) NULL,
    [Role] int NOT NULL,
    [IsActive] bit NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_Users] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [Models] (
    [Id] int NOT NULL IDENTITY,
    [BrandId] int NOT NULL,
    [Name] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_Models] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Models_Brands_BrandId] FOREIGN KEY ([BrandId]) REFERENCES [Brands] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [ServiceOfferings] (
    [Id] uniqueidentifier NOT NULL,
    [ServiceCenterId] uniqueidentifier NOT NULL,
    [Name] nvarchar(max) NOT NULL,
    [Description] nvarchar(max) NULL,
    [Price] decimal(18,2) NOT NULL,
    CONSTRAINT [PK_ServiceOfferings] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ServiceOfferings_ServiceCenters_ServiceCenterId] FOREIGN KEY ([ServiceCenterId]) REFERENCES [ServiceCenters] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [DeviceSignatures] (
    [Id] uniqueidentifier NOT NULL,
    [UserId] uniqueidentifier NOT NULL,
    [DeviceHash] nvarchar(max) NOT NULL,
    [DailyScanCount] int NOT NULL,
    [LastScanDate] datetime2 NOT NULL,
    CONSTRAINT [PK_DeviceSignatures] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_DeviceSignatures_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [Posts] (
    [Id] uniqueidentifier NOT NULL,
    [UserId] uniqueidentifier NOT NULL,
    [Title] nvarchar(max) NOT NULL,
    [Content] nvarchar(max) NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    [IsFlagged] bit NOT NULL,
    [IsDeleted] bit NOT NULL,
    CONSTRAINT [PK_Posts] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Posts_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [RefreshTokens] (
    [Id] uniqueidentifier NOT NULL,
    [UserId] uniqueidentifier NOT NULL,
    [Token] nvarchar(max) NOT NULL,
    [ExpiresAt] datetime2 NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    [RevokedAt] datetime2 NULL,
    [ReplacedByToken] nvarchar(max) NULL,
    CONSTRAINT [PK_RefreshTokens] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_RefreshTokens_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [UserPreferences] (
    [Id] uniqueidentifier NOT NULL,
    [UserId] uniqueidentifier NOT NULL,
    [NotificationsEnabled] bit NOT NULL,
    [Theme] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_UserPreferences] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_UserPreferences_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [ModelSpecs] (
    [Id] int NOT NULL IDENTITY,
    [ModelId] int NOT NULL,
    [Key] nvarchar(max) NOT NULL,
    [Value] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_ModelSpecs] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ModelSpecs_Models_ModelId] FOREIGN KEY ([ModelId]) REFERENCES [Models] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [ModelTags] (
    [Id] int NOT NULL IDENTITY,
    [ModelId] int NOT NULL,
    [Tag] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_ModelTags] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ModelTags_Models_ModelId] FOREIGN KEY ([ModelId]) REFERENCES [Models] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [Vehicles] (
    [Id] uniqueidentifier NOT NULL,
    [UserId] uniqueidentifier NOT NULL,
    [BrandId] int NOT NULL,
    [ModelId] int NOT NULL,
    [Year] int NOT NULL,
    [PlateNumber] nvarchar(max) NOT NULL,
    [CurrentMileage] int NOT NULL,
    CONSTRAINT [PK_Vehicles] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Vehicles_Brands_BrandId] FOREIGN KEY ([BrandId]) REFERENCES [Brands] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_Vehicles_Models_ModelId] FOREIGN KEY ([ModelId]) REFERENCES [Models] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Vehicles_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE NO ACTION
);
GO

CREATE TABLE [PostImages] (
    [Id] uniqueidentifier NOT NULL,
    [PostId] uniqueidentifier NOT NULL,
    [FilePath] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_PostImages] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_PostImages_Posts_PostId] FOREIGN KEY ([PostId]) REFERENCES [Posts] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [Bookings] (
    [Id] uniqueidentifier NOT NULL,
    [ServiceCenterId] uniqueidentifier NOT NULL,
    [UserId] uniqueidentifier NOT NULL,
    [VehicleId] uniqueidentifier NULL,
    [StartTime] datetime2 NOT NULL,
    [EndTime] datetime2 NOT NULL,
    [Status] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_Bookings] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Bookings_ServiceCenters_ServiceCenterId] FOREIGN KEY ([ServiceCenterId]) REFERENCES [ServiceCenters] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_Bookings_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_Bookings_Vehicles_VehicleId] FOREIGN KEY ([VehicleId]) REFERENCES [Vehicles] ([Id])
);
GO

CREATE TABLE [MaintenanceLogs] (
    [Id] uniqueidentifier NOT NULL,
    [VehicleId] uniqueidentifier NOT NULL,
    [Date] datetime2 NOT NULL,
    [Description] nvarchar(max) NOT NULL,
    [ChangedParts] nvarchar(max) NULL,
    [Mileage] int NOT NULL,
    CONSTRAINT [PK_MaintenanceLogs] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_MaintenanceLogs_Vehicles_VehicleId] FOREIGN KEY ([VehicleId]) REFERENCES [Vehicles] ([Id]) ON DELETE CASCADE
);
GO

CREATE INDEX [IX_Bookings_ServiceCenterId] ON [Bookings] ([ServiceCenterId]);
GO

CREATE INDEX [IX_Bookings_UserId] ON [Bookings] ([UserId]);
GO

CREATE INDEX [IX_Bookings_VehicleId] ON [Bookings] ([VehicleId]);
GO

CREATE INDEX [IX_DeviceSignatures_UserId] ON [DeviceSignatures] ([UserId]);
GO

CREATE INDEX [IX_MaintenanceLogs_VehicleId] ON [MaintenanceLogs] ([VehicleId]);
GO

CREATE INDEX [IX_Models_BrandId] ON [Models] ([BrandId]);
GO

CREATE INDEX [IX_ModelSpecs_ModelId] ON [ModelSpecs] ([ModelId]);
GO

CREATE INDEX [IX_ModelTags_ModelId] ON [ModelTags] ([ModelId]);
GO

CREATE INDEX [IX_PostImages_PostId] ON [PostImages] ([PostId]);
GO

CREATE INDEX [IX_Posts_UserId] ON [Posts] ([UserId]);
GO

CREATE INDEX [IX_RefreshTokens_UserId] ON [RefreshTokens] ([UserId]);
GO

CREATE INDEX [IX_ServiceOfferings_ServiceCenterId] ON [ServiceOfferings] ([ServiceCenterId]);
GO

CREATE UNIQUE INDEX [IX_UserPreferences_UserId] ON [UserPreferences] ([UserId]);
GO

CREATE UNIQUE INDEX [IX_Users_Email] ON [Users] ([Email]);
GO

CREATE INDEX [IX_Vehicles_BrandId] ON [Vehicles] ([BrandId]);
GO

CREATE INDEX [IX_Vehicles_ModelId] ON [Vehicles] ([ModelId]);
GO

CREATE INDEX [IX_Vehicles_UserId] ON [Vehicles] ([UserId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260226153705_InitialCreate', N'8.0.10');
GO

COMMIT;
GO

