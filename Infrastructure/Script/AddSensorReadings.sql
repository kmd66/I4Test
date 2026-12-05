USE [I4Test]
GO

IF EXISTS(SELECT 1 FROM sys.procedures WHERE [object_id] = OBJECT_ID('dbo.AddSensorReadings'))
	DROP PROCEDURE dbo.AddSensorReadings
GO

CREATE PROCEDURE dbo.AddSensorReadings
    @Json NVARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.SensorRecords
    (
        Id,
        DeviceId,
        Metric,
        Ts,
        [Value],
        Seq,
        Processing
    )
    SELECT
        s.Id,
        s.DeviceId,
        s.Metric,
        s.Ts,
        s.[Value],
        s.Seq,
        s.Processing
    FROM OPENJSON(@Json)
    WITH
    (
        Id UNIQUEIDENTIFIER '$.Id',
        DeviceId NVARCHAR(100) '$.DeviceId',
        Metric INT '$.Metric',
        Ts DATETIME2 '$.Ts',
        [Value] FLOAT '$.Value',
        Seq BIGINT '$.Seq',
        Processing BIT '$.Processing'
    ) s
    WHERE NOT EXISTS
    (
        SELECT 1
        FROM dbo.SensorRecords r
        WHERE r.Id = s.Id
    );
END