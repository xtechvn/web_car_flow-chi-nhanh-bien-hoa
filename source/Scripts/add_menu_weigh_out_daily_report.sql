-- Báo cáo kết quả cân xe xuất hàng theo ngày (trang riêng)
-- Card trang chủ = Menu con của Menu Id 115
-- Chạy sqlcmd với UTF-8: sqlcmd ... -f 65001 -i add_menu_weigh_out_daily_report.sql
SET XACT_ABORT ON;
BEGIN TRANSACTION;

DECLARE @HomeMenuId INT = 115;
DECLARE @PermissionTruyCap INT = 1;
DECLARE @Link NVARCHAR(200) = N'/SummaryReport/WeighOutDailyReport';
DECLARE @MenuId INT;

SELECT @MenuId = Id FROM dbo.Menu WHERE Link = @Link AND ParentId = @HomeMenuId;

IF @MenuId IS NULL
BEGIN
    DECLARE @FullParent VARCHAR(100);
    SELECT @FullParent = CASE WHEN ISNULL(FullParent, '') = '' THEN CAST(Id AS VARCHAR(20))
                              ELSE FullParent + ',' + CAST(Id AS VARCHAR(20)) END
    FROM dbo.Menu WHERE Id = @HomeMenuId;

    INSERT INTO dbo.Menu (ParentId, Name, Title, MenuCode, Description, Status, CreatedOn, Icon, Link, OrderNo, FullParent)
    VALUES (@HomeMenuId, N'Cân xe xuất hàng', N'Báo cáo kết quả cân xe xuất hàng theo ngày',
            'WEIGH_OUT_DAILY', N'Báo cáo kết quả cân xe xuất hàng theo ngày đăng ký online',
            0, GETDATE(), N'/images/icons/icon-obd-setting.svg', @Link,
            (SELECT ISNULL(MAX(OrderNo), 0) + 1 FROM dbo.Menu WHERE ParentId = @HomeMenuId),
            @FullParent);

    SET @MenuId = SCOPE_IDENTITY();
END
ELSE
BEGIN
    UPDATE dbo.Menu
    SET Name = N'Cân xe xuất hàng',
        Title = N'Báo cáo kết quả cân xe xuất hàng theo ngày',
        MenuCode = 'WEIGH_OUT_DAILY'
    WHERE Id = @MenuId;
END

IF OBJECT_ID(N'dbo.MenuPermissions', N'U') IS NOT NULL
    AND NOT EXISTS (SELECT 1 FROM dbo.MenuPermissions WHERE MenuId = @MenuId AND PermissionId = @PermissionTruyCap)
BEGIN
    INSERT INTO dbo.MenuPermissions (MenuId, PermissionId) VALUES (@MenuId, @PermissionTruyCap);
END

INSERT INTO dbo.RolePermission (RoleId, MenuId, PermissionId)
SELECT DISTINCT rp.RoleId, @MenuId, @PermissionTruyCap
FROM dbo.RolePermission rp
WHERE rp.MenuId IN (SELECT Id FROM dbo.Menu WHERE Id = 127 OR ParentId = 115)
  AND rp.PermissionId = @PermissionTruyCap
  AND NOT EXISTS (SELECT 1 FROM dbo.RolePermission x
                  WHERE x.RoleId = rp.RoleId AND x.MenuId = @MenuId AND x.PermissionId = @PermissionTruyCap);

SELECT * FROM dbo.Menu WHERE Id = @MenuId;
COMMIT TRANSACTION;
