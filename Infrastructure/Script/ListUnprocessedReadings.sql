USE [I4Test]
GO

IF EXISTS(SELECT 1 FROM sys.procedures WHERE [object_id] = OBJECT_ID('dbo.ListUnprocessedReadings'))
	DROP PROCEDURE dbo.ListUnprocessedReadings
GO

CREATE PROCEDURE dbo.ListUnprocessedReadings
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP 20000 
        CAST(ROW_NUMBER() OVER (ORDER BY Ts) AS INT) AS [Index], * 
    FROM dbo.SensorRecords WHERE [Processing] = 0
    ORDER BY Ts
END