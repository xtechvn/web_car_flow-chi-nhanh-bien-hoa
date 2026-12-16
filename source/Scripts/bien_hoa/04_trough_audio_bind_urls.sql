/*
  Gắn URL audio máng (AllCode Type=TROUGH_AUDIO) cho Biên Hòa.
  Đổi @Base khi publish domain thật.
*/
USE [Cargill_Bien_Hoa];
GO

DECLARE @Base nvarchar(200) = N'https://be.cargillbienhoa.vn/audio/trough';

UPDATE dbo.AllCode SET Description = @Base + N'/so_1.mp3' WHERE [Type]=N'TROUGH_AUDIO' AND CodeValue=1;
UPDATE dbo.AllCode SET Description = @Base + N'/so_2.mp3' WHERE [Type]=N'TROUGH_AUDIO' AND CodeValue=2;
UPDATE dbo.AllCode SET Description = @Base + N'/so_3.mp3' WHERE [Type]=N'TROUGH_AUDIO' AND CodeValue=3;
UPDATE dbo.AllCode SET Description = @Base + N'/so_4.mp3' WHERE [Type]=N'TROUGH_AUDIO' AND CodeValue=4;
UPDATE dbo.AllCode SET Description = @Base + N'/so_5.mp3' WHERE [Type]=N'TROUGH_AUDIO' AND CodeValue=5;
UPDATE dbo.AllCode SET Description = @Base + N'/so_6.mp3' WHERE [Type]=N'TROUGH_AUDIO' AND CodeValue=6;

SELECT CodeValue, Description FROM dbo.AllCode WHERE [Type]=N'TROUGH_AUDIO' ORDER BY CodeValue;
GO
