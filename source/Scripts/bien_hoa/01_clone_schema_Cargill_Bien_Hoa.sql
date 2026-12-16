/*
  Biên Hòa — tạo DB SQL schema (tables + stored procedures + views/functions)
  nguồn: Cargill_BinhDuong_v2 → Cargill_Bien_Hoa

  Yêu cầu: quyền sysadmin / ALTER ANY DATABASE trên SQL Server.
  Chạy trên SSMS hoặc:
    sqlcmd -S 103.163.216.60,1433 -U adavigo -P "***" -C -I -i 01_clone_schema_Cargill_Bien_Hoa.sql

  Lưu ý: DBCC CLONEDATABASE chỉ copy SCHEMA (không copy data nghiệp vụ).
  Sau bước này chạy tiếp 02_seed_config_from_binhduong.sql để copy AllCode/Menu/User/ObdConfig.
*/
SET NOCOUNT ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO

USE master;
GO

IF DB_ID(N'Cargill_BinhDuong_v2') IS NULL
BEGIN
    RAISERROR(N'Không tìm thấy nguồn Cargill_BinhDuong_v2.', 16, 1);
    RETURN;
END
GO

IF DB_ID(N'Cargill_Bien_Hoa') IS NOT NULL
BEGIN
    PRINT N'Drop existing empty/old Cargill_Bien_Hoa...';
    ALTER DATABASE [Cargill_Bien_Hoa] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE [Cargill_Bien_Hoa];
END
GO

PRINT N'Cloning schema Cargill_BinhDuong_v2 → Cargill_Bien_Hoa...';
DBCC CLONEDATABASE (N'Cargill_BinhDuong_v2', N'Cargill_Bien_Hoa')
    WITH VERIFY_CLONEDB, NO_STATISTICS, NO_QUERYSTORE;
GO

ALTER DATABASE [Cargill_Bien_Hoa] SET READ_WRITE WITH NO_WAIT;
GO

-- Đảm bảo login adavigo có user trong DB mới (nếu chưa map)
USE [Cargill_Bien_Hoa];
GO
IF NOT EXISTS (SELECT 1 FROM sys.database_principals WHERE name = N'adavigo')
BEGIN
    CREATE USER [adavigo] FOR LOGIN [adavigo];
END
ALTER ROLE [db_owner] ADD MEMBER [adavigo];
GO

SELECT
    DB_NAME() AS [Database],
    (SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_TYPE = 'BASE TABLE') AS [Tables],
    (SELECT COUNT(*) FROM sys.procedures) AS [Procedures],
    (SELECT COUNT(*) FROM sys.views) AS [Views];
GO

PRINT N'Done schema clone. Next: 02_seed_config_from_binhduong.sql';
GO
