USE [I4Test]
GO

IF EXISTS(SELECT 1 FROM sys.procedures WHERE [object_id] = OBJECT_ID('dbo.GetSensorAggregation'))
	DROP PROCEDURE dbo.GetSensorAggregation
GO
CREATE OR ALTER PROCEDURE dbo.GetSensorAggregation
(
    @DeviceId NVARCHAR(100),
    @Metric INT,
    @From DATETIME2,
    @To DATETIME2,
    @BucketSize INT
)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        DATEADD(
            SECOND,
            (DATEDIFF(SECOND, @From, Ts) / @BucketSize) * @BucketSize,
            @From
        ) AS BucketStart,

        COUNT(*) AS [Count],
        AVG(Value) AS Average,
        MIN(Value) AS Min,
        MAX(Value) AS Max

    FROM SensorRecords

    WHERE
        DeviceId = @DeviceId
        AND Metric = @Metric
        AND Accept = 1
        AND Ts >= @From
        AND Ts < @To

    GROUP BY DATEDIFF(SECOND, @From, Ts) / @BucketSize

    ORDER BY BucketStart;

END
GO