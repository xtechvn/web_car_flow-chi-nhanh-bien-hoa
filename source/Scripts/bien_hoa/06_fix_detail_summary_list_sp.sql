/*
  Biên Hòa — SP danh sách chi tiết /SummaryReport/DetailSummaryReport.

  - Giờ vào máng / ra máng lấy MIN(StartDate) / MAX(EndDate) từ TroughWeight
    (không dùng VehicleInspection bị ghi đè khi chọn lại máng / máng cuối).
  - Fallback: giờ trên VehicleInspection; nếu vào máng sau ra máng thì lấy giờ gọi loa.
  - Trả thêm CheckerName, ForkliftName (Bước 5).

  Chạy:
    sqlcmd -S 103.163.216.60,1433 -U adavigo -P "***" -C -I -f 65001 -d Cargill_Bien_Hoa -i 06_fix_detail_summary_list_sp.sql
*/
SET NOCOUNT ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO

USE [Cargill_Bien_Hoa];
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
