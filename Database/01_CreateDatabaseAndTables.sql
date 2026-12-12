IF DB_ID(N'TaskFlowSecureDb') IS NULL
    CREATE DATABASE TaskFlowSecureDb;
GO

USE TaskFlowSecureDb;
GO

IF OBJECT_ID('dbo.Categories','U') IS NULL
CREATE TABLE dbo.Categories (
    CategoryId INT IDENTITY(1,1) PRIMARY KEY,
    CategoryName NVARCHAR(60) NOT NULL UNIQUE
);
IF OBJECT_ID('dbo.Statuses','U') IS NULL
CREATE TABLE dbo.Statuses (
    StatusId INT IDENTITY(1,1) PRIMARY KEY,
    StatusName NVARCHAR(40) NOT NULL UNIQUE
);
IF OBJECT_ID('dbo.Tasks','U') IS NULL
CREATE TABLE dbo.Tasks (
    TaskId INT IDENTITY(1,1) PRIMARY KEY,
    Title NVARCHAR(120) NOT NULL,
    Description NVARCHAR(1000) NULL,
    CategoryId INT NOT NULL,
    StatusId INT NOT NULL,
    DueDate DATETIME2 NULL,
    CreatedDate DATETIME2 NOT NULL CONSTRAINT DF_Tasks_CreatedDate DEFAULT SYSUTCDATETIME(),
    CONSTRAINT FK_Tasks_Categories FOREIGN KEY(CategoryId) REFERENCES dbo.Categories(CategoryId),
    CONSTRAINT FK_Tasks_Statuses FOREIGN KEY(StatusId) REFERENCES dbo.Statuses(StatusId),
    CONSTRAINT CK_Tasks_Title CHECK (LEN(LTRIM(RTRIM(Title))) >= 3)
);
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Categories)
INSERT INTO dbo.Categories(CategoryName) VALUES
(N'Development'),(N'Learning'),(N'Testing'),(N'Documentation'),(N'Meetings');

IF NOT EXISTS (SELECT 1 FROM dbo.Statuses)
INSERT INTO dbo.Statuses(StatusName) VALUES
(N'Pending'),(N'In Progress'),(N'Completed'),(N'On Hold');

IF NOT EXISTS (SELECT 1 FROM dbo.Tasks)
INSERT INTO dbo.Tasks(Title,Description,CategoryId,StatusId,DueDate)
VALUES
(N'Complete .NET training',N'Finish the assigned learning modules.',2,1,DATEADD(day,7,SYSUTCDATETIME())),
(N'Build TaskFlow API',N'Implement task endpoints and validation.',1,2,DATEADD(day,3,SYSUTCDATETIME())),
(N'Prepare project notes',N'Document setup and key design decisions.',4,3,NULL);
GO
IF OBJECT_ID('dbo.Users', 'U') IS NULL
CREATE TABLE dbo.Users (
    UserId INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(50) NOT NULL UNIQUE,
    Email NVARCHAR(150) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(MAX) NOT NULL,
    Role NVARCHAR(20) NOT NULL DEFAULT 'User',
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
);
GO
IF OBJECT_ID('dbo.Projects', 'U') IS NULL
CREATE TABLE dbo.Projects
(
    ProjectId INT IDENTITY(1,1) PRIMARY KEY,
    ProjectName NVARCHAR(100) NOT NULL,
    Description NVARCHAR(500) NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    DueDate DATETIME2 NULL,
    Status NVARCHAR(30) NOT NULL DEFAULT 'Active'
);
GO