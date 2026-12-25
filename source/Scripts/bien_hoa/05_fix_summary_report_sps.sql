/*
  Biên Hòa — sửa SP báo cáo /SummaryReport (không đụng SP vận hành).

  Nguyên nhân báo cáo = 0:
  - Cửa sổ ca lấy RecordNumber=1 → dễ lấy xe sau cut-off, kết hợp @ToDate = TIME_RESET
    tạo khoảng RegisterDateOnline rỗng.
  - Khối lượng đọc TroughWeight.VehicleTroughWeight đang = 0 dù đã cân vào/ra.

  Cách sửa (chỉ báo cáo):
  - Ca = TIME_RESET hôm trước → TIME_RESET ngày chọn (AllCode TIME_RESET, mặc định 17:55).
  - Kg = TroughWeight nếu > 0, không thì VehicleInspection.VehicleTroughWeight,
    không thì |cân ra − cân vào| khi đã hoàn thành cân.

  Chạy (bắt buộc -f 65001 để không lỗi font tiếng Việt):
    sqlcmd -S 103.163.216.60,1433 -U adavigo -P "***" -C -I -f 65001 -d Cargill_Bien_Hoa -i 05_fix_summary_report_sps.sql
*/
SET NOCOUNT ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO

USE [Cargill_Bien_Hoa];
GO

CREATE OR ALTER PROCEDURE [dbo].[SP_CountTotalVehicleInspectionSynthetic]
    @FromDate datetime,
    @ToDate datetime
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @CutH int = 17, @CutM int = 55;
    SELECT TOP 1
        @CutH = DATEPART(HOUR, UpdateTime),
        @CutM = DATEPART(MINUTE, UpdateTime)
    FROM dbo.AllCode
    WHERE [Type] = N'TIME_RESET' AND UpdateTime IS NOT NULL;

    DECLARE @BaseDate datetime = CAST(ISNULL(@FromDate, GETDATE()) AS date);
    DECLARE @ShiftEndTime datetime = DATEADD(MINUTE, @CutM, DATEADD(HOUR, @CutH, @BaseDate));
    DECLARE @ShiftStartTime datetime = DATEADD(DAY, -1, @ShiftEndTime);
    DECLARE @ShiftStartTimeComeOut datetime = DATEADD(HOUR, 16, @BaseDate);

    ;WITH V AS (
        SELECT
            VI.Id,
            VI.RegisterDateOnline,
            VI.VehicleArrivalDate,
            VI.VehicleWeighingStatus,
            VI.VehicleWeighingTimeComeIn,
            VI.VehicleWeighingTimeComplete,
            VI.VehicleTroughTimeComeOut,
            VI.VehicleLoadTaken,
            VI.VehicleNumber,
            CAST(
                CASE
                    WHEN ISNULL(TW.TwKg, 0) > 0 THEN TW.TwKg
                    WHEN ISNULL(VI.VehicleTroughWeight, 0) > 0 THEN VI.VehicleTroughWeight
                    WHEN VI.VehicleWeighingStatus = 0
                         AND VI.VehicleWeightIn IS NOT NULL
                         AND VI.VehicleWeightOut IS NOT NULL
                        THEN ABS(VI.VehicleWeightOut - VI.VehicleWeightIn)
                    ELSE 0
                END
            AS decimal(18, 3)) AS WeightKg,
            ISNULL(TC.TotalTrough, 0) AS TotalTrough
        FROM dbo.VehicleInspection VI
        OUTER APPLY (
            SELECT SUM(T.VehicleTroughWeight) AS TwKg
            FROM dbo.TroughWeight T
            WHERE T.VehicleInspectionId = VI.Id
        ) TW
        OUTER APPLY (
            SELECT COUNT(*) AS TotalTrough
            FROM dbo.TroughWeight T
            WHERE T.VehicleInspectionId = VI.Id
        ) TC
        WHERE VI.RegisterDateOnline >= @ShiftStartTime
          AND VI.RegisterDateOnline <  @ShiftEndTime
    )
    SELECT
        COUNT(*) AS TotalCar,
        SUM(CASE WHEN VehicleWeighingStatus = 0 THEN 1 ELSE 0 END) AS TotalCarCompleted,
        SUM(CASE WHEN VehicleWeighingStatus IS NULL OR VehicleWeighingStatus <> 0 THEN 1 ELSE 0 END) AS TotalCarUnfinished,
        SUM(CASE WHEN VehicleArrivalDate >= @ShiftStartTimeComeOut THEN 1 ELSE 0 END) AS TotalCarArriving16h,
        SUM(CASE WHEN TotalTrough > 1 THEN 1 ELSE 0 END) AS TotalCarMultipleTrough,
        (SELECT COUNT(*) FROM dbo.TroughWeight T INNER JOIN V ON V.Id = T.VehicleInspectionId WHERE T.TroughType = 1) AS TotalTroughType1,
        (SELECT COUNT(*) FROM dbo.TroughWeight T INNER JOIN V ON V.Id = T.VehicleInspectionId WHERE T.TroughType = 2) AS TotalTroughType2,
        (SELECT COUNT(*) FROM dbo.TroughWeight T INNER JOIN V ON V.Id = T.VehicleInspectionId WHERE T.TroughType = 3) AS TotalTroughType3,
        (SELECT COUNT(*) FROM dbo.TroughWeight T INNER JOIN V ON V.Id = T.VehicleInspectionId WHERE T.TroughType = 4) AS TotalTroughType4,
        (SELECT COUNT(*) FROM dbo.TroughWeight T INNER JOIN V ON V.Id = T.VehicleInspectionId WHERE T.TroughType = 5) AS TotalTroughType5,
        (SELECT COUNT(*) FROM dbo.TroughWeight T INNER JOIN V ON V.Id = T.VehicleInspectionId WHERE T.TroughType = 6) AS TotalTroughType6,
        (SELECT COUNT(*) FROM dbo.TroughWeight T INNER JOIN V ON V.Id = T.VehicleInspectionId WHERE T.TroughType = 7) AS TotalTroughType7,
        (SELECT COUNT(*) FROM dbo.TroughWeight T INNER JOIN V ON V.Id = T.VehicleInspectionId WHERE T.TroughType = 8) AS TotalTroughType8,
        SUM(CASE WHEN V.VehicleWeighingStatus = 0 THEN V.WeightKg / 1000.0 ELSE 0 END) AS TotalWeightTroughType,
        SUM(CASE WHEN V.VehicleWeighingStatus = 0 AND V.VehicleArrivalDate >= @ShiftStartTimeComeOut
                 THEN V.WeightKg / 1000.0 ELSE 0 END) AS TotalWeightAfter16h,
        SUM(ISNULL(V.VehicleLoadTaken, 0)) / 1000.0 AS TotalVehicleLoadTaken,
        (
            ISNULL((
                SELECT SUM(ISNULL(I.VehicleWeightMax, 0)) / 1000.0
                FROM V V2
                LEFT JOIN dbo.Inspection I ON I.VehicleNumber = V2.VehicleNumber
            ), 0)
            - SUM(CASE WHEN V.VehicleWeighingStatus = 0 THEN V.WeightKg / 1000.0 ELSE 0 END)
        ) AS TotalWeightNotCompleted,
        (SELECT SUM(CASE WHEN ISNULL(T.VehicleTroughWeight, 0) > 0 THEN T.VehicleTroughWeight ELSE V.WeightKg END) / 1000.0
         FROM dbo.TroughWeight T INNER JOIN V ON V.Id = T.VehicleInspectionId WHERE T.TroughType = 1) AS TotalWeightTroughType1,
        (SELECT SUM(CASE WHEN ISNULL(T.VehicleTroughWeight, 0) > 0 THEN T.VehicleTroughWeight ELSE V.WeightKg END) / 1000.0
         FROM dbo.TroughWeight T INNER JOIN V ON V.Id = T.VehicleInspectionId WHERE T.TroughType = 2) AS TotalWeightTroughType2,
        (SELECT SUM(CASE WHEN ISNULL(T.VehicleTroughWeight, 0) > 0 THEN T.VehicleTroughWeight ELSE V.WeightKg END) / 1000.0
         FROM dbo.TroughWeight T INNER JOIN V ON V.Id = T.VehicleInspectionId WHERE T.TroughType = 3) AS TotalWeightTroughType3,
        (SELECT SUM(CASE WHEN ISNULL(T.VehicleTroughWeight, 0) > 0 THEN T.VehicleTroughWeight ELSE V.WeightKg END) / 1000.0
         FROM dbo.TroughWeight T INNER JOIN V ON V.Id = T.VehicleInspectionId WHERE T.TroughType = 4) AS TotalWeightTroughType4,
        (SELECT SUM(CASE WHEN ISNULL(T.VehicleTroughWeight, 0) > 0 THEN T.VehicleTroughWeight ELSE V.WeightKg END) / 1000.0
         FROM dbo.TroughWeight T INNER JOIN V ON V.Id = T.VehicleInspectionId WHERE T.TroughType = 5) AS TotalWeightTroughType5,
        (SELECT SUM(CASE WHEN ISNULL(T.VehicleTroughWeight, 0) > 0 THEN T.VehicleTroughWeight ELSE V.WeightKg END) / 1000.0
         FROM dbo.TroughWeight T INNER JOIN V ON V.Id = T.VehicleInspectionId WHERE T.TroughType = 6) AS TotalWeightTroughType6,
        (SELECT SUM(CASE WHEN ISNULL(T.VehicleTroughWeight, 0) > 0 THEN T.VehicleTroughWeight ELSE V.WeightKg END) / 1000.0
         FROM dbo.TroughWeight T INNER JOIN V ON V.Id = T.VehicleInspectionId WHERE T.TroughType = 7) AS TotalWeightTroughType7,
        (SELECT SUM(CASE WHEN ISNULL(T.VehicleTroughWeight, 0) > 0 THEN T.VehicleTroughWeight ELSE V.WeightKg END) / 1000.0
         FROM dbo.TroughWeight T INNER JOIN V ON V.Id = T.VehicleInspectionId WHERE T.TroughType = 8) AS TotalWeightTroughType8,
        ROUND(DATEDIFF(SECOND,
            MIN(V.VehicleWeighingTimeComeIn),
            MAX(V.VehicleWeighingTimeComplete)
        ) / 3600.0, 2) AS TotalTimeWorkInHour,
        MAX(V.VehicleTroughTimeComeOut) AS MaxVehicleTimeOutToday,
        ROUND(DATEDIFF(SECOND,
            MIN(V.VehicleWeighingTimeComeIn),
            MAX(CASE WHEN V.VehicleWeighingStatus = 0 THEN V.VehicleWeighingTimeComplete END)
        ) / 3600.0, 2) AS TotalTimeInHour,
        ROUND(DATEDIFF(SECOND,
            MIN(V.VehicleWeighingTimeComeIn),
            MAX(CASE WHEN V.VehicleWeighingStatus = 0 THEN V.VehicleWeighingTimeComplete END)
        ) / 3600.0, 2)
        / NULLIF(SUM(CASE WHEN V.VehicleWeighingStatus = 0 THEN 1 ELSE 0 END), 0) AS AvgTimePerCompletedCar_Hour,
        SUM(CASE WHEN V.VehicleWeighingStatus = 0 THEN V.WeightKg / 1000.0 ELSE 0 END)
        / NULLIF(ROUND(DATEDIFF(SECOND, MIN(V.VehicleArrivalDate), MAX(V.VehicleWeighingTimeComplete)) / 3600.0, 2), 0)
            AS AverageProductivity
    FROM V;
END
GO

CREATE OR ALTER PROCEDURE [dbo].[SP_GetListVehicleInspectionSynthetic]
    @FromDate datetime,
    @ToDate datetime,
    @LoadType int
AS
BEGIN
    SET NOCOUNT ON;
    IF @LoadType = -1 SET @LoadType = NULL;

    DECLARE @CutH int = 17, @CutM int = 55;
    SELECT TOP 1
        @CutH = DATEPART(HOUR, UpdateTime),
        @CutM = DATEPART(MINUTE, UpdateTime)
    FROM dbo.AllCode
    WHERE [Type] = N'TIME_RESET' AND UpdateTime IS NOT NULL;

    DECLARE @BaseDate datetime = CAST(ISNULL(@FromDate, GETDATE()) AS date);
    DECLARE @ShiftEndTime datetime = DATEADD(MINUTE, @CutM, DATEADD(HOUR, @CutH, @BaseDate));
    DECLARE @ShiftStartTime datetime = DATEADD(DAY, -1, @ShiftEndTime);

    ;WITH TroughAgg AS (
        SELECT
            T.VehicleInspectionId,
            STRING_AGG(CAST(T.TroughType AS nvarchar(10)), ',')
                WITHIN GROUP (ORDER BY T.TroughType) AS TroughTypes,
            SUM(T.VehicleTroughWeight) AS TotalVehicleTroughWeight,
            MIN(T.StartDate) AS MinStart,
            MAX(T.EndDate) AS MaxEnd
        FROM dbo.TroughWeight T
        GROUP BY T.VehicleInspectionId
    )
    SELECT
        V.Id, RecordNumber, CustomerName, VehicleNumber, RegisterDateOnline, DriverName, LicenseNumber, PhoneNumber,
        VehicleLoad, VehicleStatus, LoadType, V.TroughType,
        VehicleWeighingTimeComeIn, VehicleWeighingTimeComeOut,
        COALESCE(
            TA.MinStart,
            CASE
                WHEN V.VehicleTroughTimeComeIn IS NOT NULL
                     AND (V.VehicleTroughTimeComeOut IS NULL OR V.VehicleTroughTimeComeIn <= DATEADD(MINUTE, 1, V.VehicleTroughTimeComeOut))
                    THEN V.VehicleTroughTimeComeIn
                ELSE V.TimeCallVehicleTroughTimeComeIn
            END
        ) AS VehicleTroughTimeComeIn,
        VehicleArrivalDate,
        LoadingStatus, VehicleWeighingType, VehicleWeighedstatus, VehicleWeighingStatus,
        IssueCreateDate, IssueUpdatedDate, VehicleWeighingTimeComplete, V.VehicleTroughWeight, AudioPath, VehicleTroughStatus,
        ac.Description AS LoadTypeName, TA.TroughTypes,
        CASE
            WHEN ISNULL(TA.TotalVehicleTroughWeight, 0) > 0 THEN TA.TotalVehicleTroughWeight
            WHEN ISNULL(V.VehicleTroughWeight, 0) > 0 THEN V.VehicleTroughWeight
            WHEN V.VehicleWeighingStatus = 0 AND V.VehicleWeightIn IS NOT NULL AND V.VehicleWeightOut IS NOT NULL
                THEN ABS(V.VehicleWeightOut - V.VehicleWeightIn)
            ELSE TA.TotalVehicleTroughWeight
        END AS TotalVehicleTroughWeight,
        U.FullName,
        COALESCE(TA.MaxEnd, V.VehicleTroughTimeComeOut) AS VehicleTroughTimeComeOut,
        DATEDIFF(MINUTE,
            COALESCE(
                TA.MinStart,
                CASE
                    WHEN V.VehicleTroughTimeComeIn IS NOT NULL
                         AND (V.VehicleTroughTimeComeOut IS NULL OR V.VehicleTroughTimeComeIn <= DATEADD(MINUTE, 1, V.VehicleTroughTimeComeOut))
                        THEN V.VehicleTroughTimeComeIn
                    ELSE V.TimeCallVehicleTroughTimeComeIn
                END
            ),
            COALESCE(TA.MaxEnd, V.VehicleTroughTimeComeOut)
        ) AS totalMinutes,
        ISNULL(V.VehicleWeightIn, 0) AS VehicleWeightIn,
        ISNULL(V.VehicleWeightOut, 0) AS VehicleWeightOut,
        ISNULL(V.VehicleWeightOut, 0) - ISNULL(V.VehicleWeightIn, 0) AS NetWeight,
        LTRIM(RTRIM(V.CheckerName)) AS CheckerName,
        LTRIM(RTRIM(V.ForkliftName)) AS ForkliftName
    FROM dbo.VehicleInspection V
    LEFT JOIN dbo.AllCode ac ON V.LoadType = ac.CodeValue AND ac.[Type] = N'LOAD_TYPE'
    LEFT JOIN TroughAgg TA ON V.Id = TA.VehicleInspectionId
    LEFT JOIN dbo.[User] U ON V.UpdatedBy = U.Id
    WHERE V.RegisterDateOnline >= @ShiftStartTime
      AND V.RegisterDateOnline <  @ShiftEndTime
      AND (@LoadType IS NULL OR V.LoadType = @LoadType)
    ORDER BY V.RecordNumber ASC;
END
GO

CREATE OR ALTER PROCEDURE [dbo].[SP_GetTotalWeightByHour]
    @RegisterDateOnline datetime
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @CutH int = 17, @CutM int = 55;
    SELECT TOP 1
        @CutH = DATEPART(HOUR, UpdateTime),
        @CutM = DATEPART(MINUTE, UpdateTime)
    FROM dbo.AllCode
    WHERE [Type] = N'TIME_RESET' AND UpdateTime IS NOT NULL;

    DECLARE @BaseDate datetime = CAST(ISNULL(@RegisterDateOnline, GETDATE()) AS date);
    DECLARE @ShiftEndTime datetime = DATEADD(MINUTE, @CutM, DATEADD(HOUR, @CutH, @BaseDate));
    DECLARE @ShiftStartTime datetime = DATEADD(DAY, -1, @ShiftEndTime);

    ;WITH HoursCTE AS (
        SELECT 0 AS HourIndex
        UNION ALL
        SELECT HourIndex + 1 FROM HoursCTE WHERE HourIndex < 23
    ),
    VehicleData AS (
        SELECT
            V.Id,
            V.VehicleWeighingTimeComplete,
            (
                CASE
                    WHEN ISNULL(TW.TwKg, 0) > 0 THEN TW.TwKg
                    WHEN ISNULL(V.VehicleTroughWeight, 0) > 0 THEN V.VehicleTroughWeight
                    WHEN V.VehicleWeightIn IS NOT NULL AND V.VehicleWeightOut IS NOT NULL
                        THEN ABS(V.VehicleWeightOut - V.VehicleWeightIn)
                    ELSE 0
                END
            ) / 1000.0 AS WeightTon
        FROM dbo.VehicleInspection V WITH (NOLOCK)
        OUTER APPLY (
            SELECT SUM(T.VehicleTroughWeight) AS TwKg
            FROM dbo.TroughWeight T
            WHERE T.VehicleInspectionId = V.Id
        ) TW
        WHERE V.VehicleWeighingStatus = 0
          AND V.VehicleWeighingTimeComplete IS NOT NULL
          AND V.VehicleWeighingTimeComplete >= @ShiftStartTime
          AND V.VehicleWeighingTimeComplete <  @ShiftEndTime
    ),
    HourlyData AS (
        SELECT
            H.HourIndex,
            COUNT(DISTINCT V.Id) AS SoXe,
            ROUND(SUM(V.WeightTon), 2) AS SanLuong
        FROM HoursCTE H
        LEFT JOIN VehicleData V
            ON DATEPART(HOUR, V.VehicleWeighingTimeComplete) = H.HourIndex
        GROUP BY H.HourIndex
    )
    SELECT
        H.HourIndex AS KhungGio,
        ISNULL(H.SoXe, 0) AS SoXe,
        ISNULL(H.SanLuong, 0.00) AS SanLuong,
        CASE WHEN ISNULL(H.SanLuong, 0) > 0 THEN ROUND(H.SanLuong / 1.0, 2) ELSE 0 END AS Tan_Moi_Gio
    FROM HourlyData H
    ORDER BY H.HourIndex
    OPTION (MAXRECURSION 0);
END
GO

CREATE OR ALTER PROCEDURE [dbo].[SP_GetTotalWeightByWeightGroup]
    @RegisterDateOnline datetime
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @CutH int = 17, @CutM int = 55;
    SELECT TOP 1
        @CutH = DATEPART(HOUR, UpdateTime),
        @CutM = DATEPART(MINUTE, UpdateTime)
    FROM dbo.AllCode
    WHERE [Type] = N'TIME_RESET' AND UpdateTime IS NOT NULL;

    DECLARE @BaseDate datetime = CAST(ISNULL(@RegisterDateOnline, GETDATE()) AS date);
    DECLARE @ShiftEndTime datetime = DATEADD(MINUTE, @CutM, DATEADD(HOUR, @CutH, @BaseDate));
    DECLARE @ShiftStartTime datetime = DATEADD(DAY, -1, @ShiftEndTime);

    ;WITH VehicleSummary AS (
        SELECT
            V.Id AS VehicleInspectionId,
            (
                CASE
                    WHEN ISNULL(TW.TwKg, 0) > 0 THEN TW.TwKg
                    WHEN ISNULL(V.VehicleTroughWeight, 0) > 0 THEN V.VehicleTroughWeight
                    WHEN V.VehicleWeightIn IS NOT NULL AND V.VehicleWeightOut IS NOT NULL
                        THEN ABS(V.VehicleWeightOut - V.VehicleWeightIn)
                    ELSE 0
                END
            ) / 1000.0 AS TotalWeightTon,
            DATEDIFF(MINUTE, MIN(T.StartDate), MAX(T.EndDate)) AS ProcessMinutes
        FROM dbo.VehicleInspection V WITH (NOLOCK)
        LEFT JOIN dbo.TroughWeight T ON V.Id = T.VehicleInspectionId
        OUTER APPLY (
            SELECT SUM(TW.VehicleTroughWeight) AS TwKg
            FROM dbo.TroughWeight TW
            WHERE TW.VehicleInspectionId = V.Id
        ) TW
        WHERE V.VehicleWeighingStatus = 0
          AND V.VehicleWeighingTimeComplete IS NOT NULL
          AND V.VehicleWeighingTimeComplete >= @ShiftStartTime
          AND V.VehicleWeighingTimeComplete <  @ShiftEndTime
        GROUP BY V.Id, V.VehicleTroughWeight, V.VehicleWeightIn, V.VehicleWeightOut, TW.TwKg
    ),
    VehicleData AS (
        SELECT
            CASE
                WHEN TotalWeightTon > 30 THEN N'Nhóm I: Trên 30 tấn'
                WHEN TotalWeightTon BETWEEN 20 AND 30 THEN N'Nhóm II: 20 - 30 tấn'
                WHEN TotalWeightTon BETWEEN 10 AND 20 THEN N'Nhóm III: 10 - 20 tấn'
                WHEN TotalWeightTon BETWEEN 5  AND 10 THEN N'Nhóm IV: 5 - 10 tấn'
                WHEN TotalWeightTon BETWEEN 3  AND 5  THEN N'Nhóm V: 3 - 5 tấn'
                WHEN TotalWeightTon < 3 THEN N'Nhóm VI: Dưới 3 tấn'
                ELSE N'Không xác định'
            END AS WeightGroup,
            TotalWeightTon,
            ProcessMinutes
        FROM VehicleSummary
    )
    SELECT
        WeightGroup,
        COUNT(*) AS TotalVehicles,
        CAST(ROUND(SUM(TotalWeightTon), 2) AS decimal(10, 2)) AS TotalWeightTons,
        CAST(ROUND(SUM(TotalWeightTon), 2) AS decimal(10, 2)) AS SanLuong,
        CAST(ROUND(SUM(ProcessMinutes), 2) AS decimal(10, 2)) AS TotalProcessMinutes,
        CASE WHEN SUM(TotalWeightTon) > 0
             THEN CAST(ROUND(SUM(ProcessMinutes) / SUM(TotalWeightTon), 2) AS decimal(10, 2))
             ELSE NULL END AS SoPhut_Tren_Tan,
        CASE WHEN COUNT(*) > 0
             THEN CAST(ROUND(SUM(ProcessMinutes) / COUNT(*), 2) AS decimal(10, 2))
             ELSE NULL END AS SoPhut_Tren_Xe
    FROM VehicleData
    GROUP BY WeightGroup
    ORDER BY
        CASE
            WHEN WeightGroup LIKE N'Nhóm I%' THEN 1
            WHEN WeightGroup LIKE N'Nhóm II%' THEN 2
            WHEN WeightGroup LIKE N'Nhóm III%' THEN 3
            WHEN WeightGroup LIKE N'Nhóm IV%' THEN 4
            WHEN WeightGroup LIKE N'Nhóm V%' THEN 5
            WHEN WeightGroup LIKE N'Nhóm VI%' THEN 6
            ELSE 99
        END;
END
GO

CREATE OR ALTER PROCEDURE [dbo].[SP_GetTotalWeightByTroughType]
    @RegisterDateOnline datetime
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @CutH int = 17, @CutM int = 55;
    SELECT TOP 1
        @CutH = DATEPART(HOUR, UpdateTime),
        @CutM = DATEPART(MINUTE, UpdateTime)
    FROM dbo.AllCode
    WHERE [Type] = N'TIME_RESET' AND UpdateTime IS NOT NULL;

    DECLARE @BaseDate datetime = CAST(ISNULL(@RegisterDateOnline, GETDATE()) AS date);
    DECLARE @ShiftEndTime datetime = DATEADD(MINUTE, @CutM, DATEADD(HOUR, @CutH, @BaseDate));
    DECLARE @ShiftStartTime datetime = DATEADD(DAY, -1, @ShiftEndTime);

    ;WITH VehiclePerTrough AS (
        SELECT
            T.Id AS TroughRowId,
            T.TroughType,
            (
                CASE
                    WHEN ISNULL(T.VehicleTroughWeight, 0) > 0 THEN T.VehicleTroughWeight
                    WHEN ISNULL(V.VehicleTroughWeight, 0) > 0 THEN V.VehicleTroughWeight
                    WHEN V.VehicleWeightIn IS NOT NULL AND V.VehicleWeightOut IS NOT NULL
                        THEN ABS(V.VehicleWeightOut - V.VehicleWeightIn)
                    ELSE 0
                END
            ) / 1000.0 AS WeightTon,
            DATEDIFF(MINUTE, T.StartDate, T.EndDate) AS ProcessMinutes
        FROM dbo.VehicleInspection V WITH (NOLOCK)
        INNER JOIN dbo.TroughWeight T ON V.Id = T.VehicleInspectionId
        WHERE V.VehicleWeighingStatus = 0
          AND V.VehicleWeighingTimeComplete IS NOT NULL
          AND V.VehicleWeighingTimeComplete >= @ShiftStartTime
          AND V.VehicleWeighingTimeComplete <  @ShiftEndTime
    ),
    TroughSummary AS (
        SELECT
            TroughType,
            COUNT(*) AS SoXe,
            SUM(WeightTon) AS SanLuong,
            SUM(ProcessMinutes) / 60.0 AS TongGio,
            CASE WHEN SUM(ProcessMinutes) > 0
                 THEN ROUND(SUM(WeightTon) / (SUM(ProcessMinutes) / 60.0), 2)
                 ELSE NULL END AS Tan_Moi_Gio
        FROM VehiclePerTrough
        GROUP BY TroughType
    )
    SELECT
        N'Máng ' + CAST(TroughType AS nvarchar(50)) AS TroughType,
        SoXe,
        CAST(ROUND(SanLuong, 2) AS decimal(10, 2)) AS SanLuong,
        CAST(ROUND(TongGio, 2) AS decimal(10, 2)) AS TongGio,
        CAST(Tan_Moi_Gio AS decimal(10, 2)) AS Tan_Moi_Gio
    FROM TroughSummary
    ORDER BY TroughType;
END
GO

PRINT N'Done: SummaryReport SPs updated.';
GO
