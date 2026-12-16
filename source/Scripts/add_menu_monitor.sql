-- Thêm "Monitor" vào menu bánh răng Setting (ParentId = 122 — Chức năng hệ thống)
SET XACT_ABORT ON;
BEGIN TRANSACTION;

DECLARE @SettingsMenuId INT = 122;
DECLARE @PermissionTruyCap INT = 1;
DECLARE @Link NVARCHAR(200) = N'/Monitor';
DECLARE @MenuId INT;

SELECT @MenuId = Id FROM dbo.Menu WHERE Link = @Link AND ParentId = @SettingsMenuId;

IF @MenuId IS NULL
BEGIN
    DECLARE @FullParent VARCHAR(100);
    SELECT @FullParent = CASE WHEN ISNULL(FullParent, '') = '' THEN CAST(Id AS VARCHAR(20))
                              ELSE FullParent + ',' + CAST(Id AS VARCHAR(20)) END
    FROM dbo.Menu WHERE Id = @SettingsMenuId;

    INSERT INTO dbo.Menu (ParentId, Name, Title, MenuCode, Description, Status, CreatedOn, Icon, Link, OrderNo, FullParent)
    VALUES (
        @SettingsMenuId,
        N'Monitor',
        N'Theo dõi lịch sử xe',
        'MONITOR_VEHICLE',
        N'Tra cứu nhật ký theo biển số: đăng ký, loa cân/máng, đổi dữ liệu',
        0,
        GETDATE(),
        NULL,
        @Link,
        (SELECT ISNULL(MAX(OrderNo), 0) + 1 FROM dbo.Menu WHERE ParentId = @SettingsMenuId),
        @FullParent
    );

    SET @MenuId = SCOPE_IDENTITY();
END
ELSE
BEGIN
    UPDATE dbo.Menu
    SET Name = N'Monitor',
        Title = N'Theo dõi lịch sử xe',
        MenuCode = 'MONITOR_VEHICLE',
        Description = N'Tra cứu nhật ký theo biển số: đăng ký, loa cân/máng, đổi dữ liệu',
        Link = @Link
    WHERE Id = @MenuId;
END

IF OBJECT_ID(N'dbo.MenuPermissions', N'U') IS NOT NULL
    AND NOT EXISTS (SELECT 1 FROM dbo.MenuPermissions WHERE MenuId = @MenuId AND PermissionId = @PermissionTruyCap)
BEGIN
    INSERT INTO dbo.MenuPermissions (MenuId, PermissionId)
    VALUES (@MenuId, @PermissionTruyCap);
END
ELSE IF OBJECT_ID(N'dbo.MenuPermission', N'U') IS NOT NULL
    AND NOT EXISTS (SELECT 1 FROM dbo.MenuPermission WHERE MenuId = @MenuId AND PermissionId = @PermissionTruyCap)
BEGIN
    INSERT INTO dbo.MenuPermission (MenuId, PermissionId)
    VALUES (@MenuId, @PermissionTruyCap);
END

-- Cấp quyền cho mọi role đang có quyền truy cập menu Setting (122) hoặc các mục con của nó
INSERT INTO dbo.RolePermission (RoleId, MenuId, PermissionId)
SELECT DISTINCT rp.RoleId, @MenuId, @PermissionTruyCap
FROM dbo.RolePermission rp
WHERE rp.MenuId IN (SELECT Id FROM dbo.Menu WHERE (Id = @SettingsMenuId OR ParentId = @SettingsMenuId) AND Id <> @MenuId)
  AND rp.PermissionId = @PermissionTruyCap
  AND NOT EXISTS (
        SELECT 1 FROM dbo.RolePermission x
        WHERE x.RoleId = rp.RoleId AND x.MenuId = @MenuId AND x.PermissionId = @PermissionTruyCap
      );

SELECT Id, ParentId, Name, Title, Link, MenuCode, OrderNo FROM dbo.Menu WHERE Id = @MenuId;
SELECT RoleId, MenuId, PermissionId FROM dbo.RolePermission WHERE MenuId = @MenuId;

COMMIT TRANSACTION;
