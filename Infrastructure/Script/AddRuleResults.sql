USE [I4Test]
GO

IF EXISTS(SELECT 1 FROM sys.procedures WHERE [object_id] = OBJECT_ID('dbo.AddRuleResults'))
	DROP PROCEDURE dbo.AddRuleResults
GO

CREATE PROCEDURE dbo.AddRuleResults
 @Json NVARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.RuleResults
    (
        Id,
        ReadingId,
        RuleId
    )
    SELECT
        ISNULL(Id, NEWID()),
        ReadingId,
        RuleId
    FROM OPENJSON(@Json)
    WITH
    (
        Id UNIQUEIDENTIFIER '$.Id',
        ReadingId UNIQUEIDENTIFIER '$.ReadingId',
        RuleId NVARCHAR(100) '$.RuleId'
    ) AS source
    WHERE NOT EXISTS
    (
        SELECT 1
        FROM dbo.RuleResults target
        WHERE target.ReadingId = source.ReadingId
          AND target.RuleId = source.RuleId
    );
END
GO