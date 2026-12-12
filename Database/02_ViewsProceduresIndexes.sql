USE TaskFlowSecureDb;
GO
CREATE OR ALTER VIEW dbo.vw_TaskDetails AS
SELECT t.TaskId,t.Title,t.Description,t.DueDate,t.CreatedDate,
       c.CategoryId,c.CategoryName,s.StatusId,s.StatusName
FROM dbo.Tasks t
INNER JOIN dbo.Categories c ON t.CategoryId=c.CategoryId
INNER JOIN dbo.Statuses s ON t.StatusId=s.StatusId;
GO

CREATE OR ALTER PROCEDURE dbo.usp_GetTasksByStatus
    @StatusId INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TaskId,Title,Description,CategoryId,CategoryName,StatusId,StatusName,DueDate,CreatedDate
    FROM dbo.vw_TaskDetails
    WHERE StatusId=@StatusId
    ORDER BY CreatedDate DESC;
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name='IX_Tasks_Status_DueDate' AND object_id=OBJECT_ID('dbo.Tasks'))
CREATE INDEX IX_Tasks_Status_DueDate ON dbo.Tasks(StatusId,DueDate);
GO
