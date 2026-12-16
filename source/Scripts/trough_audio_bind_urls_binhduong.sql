-- Gắn URL audio số máng / hàng xá (wwwroot/audio/trough) vào AllCode TROUGH_AUDIO
SET NOCOUNT ON;

DECLARE @Base nvarchar(200) = N'https://be.cargillbinhduong.vn/audio/trough';

-- Đảm bảo có dòng 1..8
IF NOT EXISTS (SELECT 1 FROM dbo.AllCode WHERE [Type] = N'TROUGH_AUDIO' AND CodeValue = 1)
BEGIN
    INSERT INTO dbo.AllCode ([Type], CodeValue, Description, OrderNo, CreateDate, Status)
    VALUES
     (N'TROUGH_AUDIO', 1, N'', 1, GETDATE(), 1),
     (N'TROUGH_AUDIO', 2, N'', 2, GETDATE(), 1),
     (N'TROUGH_AUDIO', 3, N'', 3, GETDATE(), 1),
     (N'TROUGH_AUDIO', 4, N'', 4, GETDATE(), 1),
     (N'TROUGH_AUDIO', 5, N'', 5, GETDATE(), 1),
     (N'TROUGH_AUDIO', 6, N'', 6, GETDATE(), 1),
     (N'TROUGH_AUDIO', 7, N'', 7, GETDATE(), 1),
     (N'TROUGH_AUDIO', 8, N'', 8, GETDATE(), 1);
END

UPDATE dbo.AllCode SET Description = @Base + N'/so_1.mp3' WHERE [Type] = N'TROUGH_AUDIO' AND CodeValue = 1;
UPDATE dbo.AllCode SET Description = @Base + N'/so_2.mp3' WHERE [Type] = N'TROUGH_AUDIO' AND CodeValue = 2;
UPDATE dbo.AllCode SET Description = @Base + N'/so_3.mp3' WHERE [Type] = N'TROUGH_AUDIO' AND CodeValue = 3;
UPDATE dbo.AllCode SET Description = @Base + N'/so_4.mp3' WHERE [Type] = N'TROUGH_AUDIO' AND CodeValue = 4;
UPDATE dbo.AllCode SET Description = @Base + N'/so_5.mp3' WHERE [Type] = N'TROUGH_AUDIO' AND CodeValue = 5;
UPDATE dbo.AllCode SET Description = @Base + N'/so_6.mp3' WHERE [Type] = N'TROUGH_AUDIO' AND CodeValue = 6;
UPDATE dbo.AllCode SET Description = @Base + N'/so_7.mp3' WHERE [Type] = N'TROUGH_AUDIO' AND CodeValue = 7;
UPDATE dbo.AllCode SET Description = @Base + N'/so_8.mp3' WHERE [Type] = N'TROUGH_AUDIO' AND CodeValue = 8;

-- Hàng xá = CodeValue 9
IF NOT EXISTS (SELECT 1 FROM dbo.AllCode WHERE [Type] = N'TROUGH_AUDIO' AND CodeValue = 9)
BEGIN
    INSERT INTO dbo.AllCode ([Type], CodeValue, Description, OrderNo, CreateDate, Status)
    VALUES (N'TROUGH_AUDIO', 9, @Base + N'/hang_xa.mp3', 9, GETDATE(), 1);
END
ELSE
BEGIN
    UPDATE dbo.AllCode
    SET Description = @Base + N'/hang_xa.mp3', OrderNo = 9, Status = 1
    WHERE [Type] = N'TROUGH_AUDIO' AND CodeValue = 9;
END

SELECT CodeValue, Description
FROM dbo.AllCode
WHERE [Type] = N'TROUGH_AUDIO'
ORDER BY CodeValue;
GO
