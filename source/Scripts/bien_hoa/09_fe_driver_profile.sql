-- Hồ sơ tài xế quen trên cổng đăng ký Frontend.
-- Tách khỏi VehicleInspection. Không đổi luồng cấp số.
-- Chạy: sqlcmd -S ... -d Cargill_Bien_Hoa -f 65001 -i 09_fe_driver_profile.sql
SET NOCOUNT ON;
GO

IF OBJECT_ID(N'dbo.FeDriverProfile', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.FeDriverProfile
    (
        Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_FeDriverProfile PRIMARY KEY,
        PlateNumber NVARCHAR(30) NOT NULL,
        PhoneNumber NVARCHAR(20) NOT NULL,
        CustomerNames NVARCHAR(1000) NOT NULL,
        DriverName NVARCHAR(200) NULL,
        Note NVARCHAR(500) NULL,
        SessionTokenHash NVARCHAR(64) NULL,
        SessionExpiresAt DATETIME NULL,
        CreatedAt DATETIME NOT NULL CONSTRAINT DF_FeDriverProfile_CreatedAt DEFAULT (GETDATE()),
        UpdatedAt DATETIME NOT NULL CONSTRAINT DF_FeDriverProfile_UpdatedAt DEFAULT (GETDATE()),
        LastLoginAt DATETIME NULL,
        CONSTRAINT UQ_FeDriverProfile_Plate UNIQUE (PlateNumber)
    );
END
GO
