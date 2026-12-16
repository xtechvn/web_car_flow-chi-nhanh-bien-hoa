/*
  Biên Hòa — seed dữ liệu cấu hình từ Cargill_BinhDuong_v2
  (AllCode, Menu, User/Role/Permission, ObdConfig, Department…)

  KHÔNG copy dữ liệu nghiệp vụ: VehicleInspection, VehicleAudio, TroughWeight,
  Inspection, VehicleInspectionObd, VehiclePlateChangeLog, ObdConfigLog, …

  Chạy SAU 01_clone_schema_Cargill_Bien_Hoa.sql:
    sqlcmd -S 103.163.216.60,1433 -U adavigo -P "***" -C -I -d Cargill_Bien_Hoa -i 02_seed_config_from_binhduong.sql
*/
SET NOCOUNT ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO

USE [Cargill_Bien_Hoa];
GO

IF DB_ID(N'Cargill_BinhDuong_v2') IS NULL
BEGIN
    RAISERROR(N'Không tìm thấy nguồn Cargill_BinhDuong_v2.', 16, 1);
    RETURN;
END
GO

/* Xóa seed cũ (nếu chạy lại) — chỉ các bảng cấu hình */
DELETE FROM dbo.MenuPermissions;
DELETE FROM dbo.RolePermission;
DELETE FROM dbo.UserRole;
DELETE FROM dbo.UserDepart;
IF OBJECT_ID(N'dbo.ObdConfig', N'U') IS NOT NULL DELETE FROM dbo.ObdConfig;
IF OBJECT_ID(N'dbo.UserPosition', N'U') IS NOT NULL DELETE FROM dbo.UserPosition;
IF OBJECT_ID(N'dbo.[User]', N'U') IS NOT NULL DELETE FROM dbo.[User];
IF OBJECT_ID(N'dbo.AllCode', N'U') IS NOT NULL DELETE FROM dbo.AllCode;
IF OBJECT_ID(N'dbo.Menu', N'U') IS NOT NULL DELETE FROM dbo.Menu;
IF OBJECT_ID(N'dbo.Permission', N'U') IS NOT NULL DELETE FROM dbo.Permission;
IF OBJECT_ID(N'dbo.Role', N'U') IS NOT NULL DELETE FROM dbo.Role;
IF OBJECT_ID(N'dbo.Department', N'U') IS NOT NULL DELETE FROM dbo.Department;
GO

DECLARE @tables TABLE(name sysname, hasIdentity bit);
INSERT INTO @tables VALUES
(N'Department', 1),
(N'Role', 1),
(N'Permission', 1),
(N'Menu', 1),
(N'AllCode', 1),
(N'User', 1),
(N'UserPosition', 1),
(N'UserDepart', 1),
(N'UserRole', 1),
(N'RolePermission', 1),
(N'MenuPermissions', 1),
(N'ObdConfig', 1);

DECLARE @name sysname, @hasId bit, @cols nvarchar(max), @sql nvarchar(max);
DECLARE c CURSOR LOCAL FAST_FORWARD FOR SELECT name, hasIdentity FROM @tables;
OPEN c;
FETCH NEXT FROM c INTO @name, @hasId;
WHILE @@FETCH_STATUS = 0
BEGIN
    IF OBJECT_ID(N'dbo.' + @name, N'U') IS NULL
    BEGIN
        PRINT N'SKIP (missing table): ' + @name;
        FETCH NEXT FROM c INTO @name, @hasId;
        CONTINUE;
    END

    SELECT @cols = STRING_AGG(QUOTENAME(c.name), ',') WITHIN GROUP (ORDER BY c.column_id)
    FROM sys.columns c
    WHERE c.object_id = OBJECT_ID(N'dbo.' + @name)
      AND c.is_computed = 0
      AND c.system_type_id <> 189; -- timestamp/rowversion

    SET @sql = N'';
    IF @hasId = 1
        SET @sql += N'SET IDENTITY_INSERT dbo.' + QUOTENAME(@name) + N' ON; ';
    SET @sql += N'INSERT INTO dbo.' + QUOTENAME(@name) + N' (' + @cols + N') '
             +  N'SELECT ' + @cols + N' FROM Cargill_BinhDuong_v2.dbo.' + QUOTENAME(@name) + N'; ';
    IF @hasId = 1
        SET @sql += N'SET IDENTITY_INSERT dbo.' + QUOTENAME(@name) + N' OFF;';

    BEGIN TRY
        EXEC sp_executesql @sql;
        PRINT N'OK ' + @name;
    END TRY
    BEGIN CATCH
        PRINT N'FAIL ' + @name + N': ' + ERROR_MESSAGE();
    END CATCH

    FETCH NEXT FROM c INTO @name, @hasId;
END
CLOSE c;
DEALLOCATE c;
GO

-- Đổi domain audio máng (cập nhật khi có domain thật của Biên Hòa)
UPDATE dbo.AllCode
SET Description = REPLACE(Description, N'https://be.cargillbinhduong.vn', N'https://be.cargillbienhoa.vn')
WHERE [Type] = N'TROUGH_AUDIO';
GO

SELECT 'AllCode' AS t, COUNT(*) AS n FROM dbo.AllCode
UNION ALL SELECT 'Menu', COUNT(*) FROM dbo.Menu
UNION ALL SELECT 'User', COUNT(*) FROM dbo.[User]
UNION ALL SELECT 'Role', COUNT(*) FROM dbo.Role
UNION ALL SELECT 'ObdConfig', COUNT(*) FROM dbo.ObdConfig
UNION ALL SELECT 'VehicleInspection (must be 0)', COUNT(*) FROM dbo.VehicleInspection;
GO

PRINT N'Done seed config.';
GO
