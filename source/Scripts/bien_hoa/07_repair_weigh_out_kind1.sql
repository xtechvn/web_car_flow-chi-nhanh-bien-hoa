-- =============================================================================
-- B6: Net cân đầu ra (WeightKind = 1) phải là một giá trị user nhập.
-- Script gộp các dòng Kind 1 bị insert trùng và ghi lại VehicleWeightOut.
-- Rule khớp WeighOutNetRules.CanonicalOutKg:
--   dòng đầu > 0 là giá trị gốc;
--   dòng sau bằng giá trị đang giữ, hoặc bằng tổng các dòng trước, là bản insert lại;
--   dòng khác là lần user sửa.
-- Chạy: sqlcmd -S ... -d Cargill_Bien_Hoa -f 65001 -i 07_repair_weigh_out_kind1.sql
-- =============================================================================

SET NOCOUNT ON;

IF OBJECT_ID('tempdb..#Kind1') IS NOT NULL DROP TABLE #Kind1;
CREATE TABLE #Kind1
(
    VehicleInspectionId INT NOT NULL,
    Id BIGINT NOT NULL,
    SkuLine INT NOT NULL,
    NetWeightKg DECIMAL(18,3) NOT NULL,
    rn INT NOT NULL
);

INSERT INTO #Kind1 (VehicleInspectionId, Id, SkuLine, NetWeightKg, rn)
SELECT VehicleInspectionId, Id, SkuLine, NetWeightKg,
       ROW_NUMBER() OVER (PARTITION BY VehicleInspectionId ORDER BY SkuLine, Id)
FROM dbo.VehicleMultiWeight
WHERE WeightKind = 1;

IF OBJECT_ID('tempdb..#Canon') IS NOT NULL DROP TABLE #Canon;
CREATE TABLE #Canon
(
    VehicleInspectionId INT NOT NULL PRIMARY KEY,
    CanonicalKg DECIMAL(18,3) NULL,
    KeepId BIGINT NULL
);

DECLARE @Vid INT, @Id BIGINT, @Kg DECIMAL(18,3), @Rn INT;
DECLARE @Canonical DECIMAL(18,3), @RawSum DECIMAL(18,3), @KeepId BIGINT;

DECLARE veh CURSOR LOCAL FAST_FORWARD FOR
    SELECT DISTINCT VehicleInspectionId FROM #Kind1 ORDER BY VehicleInspectionId;

OPEN veh;
FETCH NEXT FROM veh INTO @Vid;
WHILE @@FETCH_STATUS = 0
BEGIN
    SET @Canonical = NULL;
    SET @RawSum = 0;
    SET @KeepId = NULL;

    DECLARE line CURSOR LOCAL FAST_FORWARD FOR
        SELECT Id, NetWeightKg, rn FROM #Kind1 WHERE VehicleInspectionId = @Vid ORDER BY rn;
    OPEN line;
    FETCH NEXT FROM line INTO @Id, @Kg, @Rn;
    WHILE @@FETCH_STATUS = 0
    BEGIN
        IF @Kg > 0
        BEGIN
            IF @Canonical IS NULL
            BEGIN
                SET @Canonical = @Kg;
                SET @RawSum = @Kg;
                SET @KeepId = @Id;
            END
            ELSE IF @Kg = @Canonical OR @Kg = @RawSum
            BEGIN
                SET @RawSum = @RawSum + @Kg;
            END
            ELSE
            BEGIN
                SET @Canonical = @Kg;
                SET @RawSum = @RawSum + @Kg;
                SET @KeepId = @Id;
            END
        END
        FETCH NEXT FROM line INTO @Id, @Kg, @Rn;
    END
    CLOSE line;
    DEALLOCATE line;

    IF @KeepId IS NULL
        SELECT TOP 1 @KeepId = Id FROM #Kind1 WHERE VehicleInspectionId = @Vid ORDER BY rn;

    INSERT INTO #Canon (VehicleInspectionId, CanonicalKg, KeepId)
    VALUES (@Vid, @Canonical, @KeepId);

    FETCH NEXT FROM veh INTO @Vid;
END
CLOSE veh;
DEALLOCATE veh;

UPDATE m
SET NetWeightKg = c.CanonicalKg,
    UpdatedDate = GETDATE()
FROM dbo.VehicleMultiWeight m
INNER JOIN #Canon c ON c.KeepId = m.Id
WHERE c.CanonicalKg IS NOT NULL
  AND m.NetWeightKg <> c.CanonicalKg;

DELETE m
FROM dbo.VehicleMultiWeight m
INNER JOIN #Canon c ON c.VehicleInspectionId = m.VehicleInspectionId
WHERE m.WeightKind = 1
  AND m.Id <> c.KeepId;

UPDATE v
SET VehicleWeightOut = c.CanonicalKg,
    UpdatedDate = GETDATE()
FROM dbo.VehicleInspection v
INNER JOIN #Canon c ON c.VehicleInspectionId = v.Id
WHERE c.CanonicalKg IS NOT NULL
  AND ISNULL(v.VehicleWeightOut, -1) <> c.CanonicalKg;

SELECT
    (SELECT COUNT(*) FROM #Canon) AS VehiclesWithKind1,
    (SELECT COUNT(*) FROM dbo.VehicleMultiWeight WHERE WeightKind = 1) AS Kind1LinesAfter,
    (SELECT COUNT(*) FROM (
        SELECT VehicleInspectionId
        FROM dbo.VehicleMultiWeight
        WHERE WeightKind = 1
        GROUP BY VehicleInspectionId
        HAVING COUNT(*) > 1
    ) d) AS VehiclesStillDuplicated;
GO
