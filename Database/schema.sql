IF DB_ID('CotizadorProyectosDb') IS NULL
BEGIN
    CREATE DATABASE CotizadorProyectosDb;
END
GO

USE CotizadorProyectosDb;
GO

IF OBJECT_ID('dbo.ProjectEstimates', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.ProjectEstimates
    (
        Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_ProjectEstimates PRIMARY KEY,
        ProjectName NVARCHAR(160) NOT NULL,
        Description NVARCHAR(1200) NULL,
        EstimatedLinesOfCode INT NOT NULL,
        HourlyRate DECIMAL(18,2) NOT NULL,
        MonthlyHoursPerPerson INT NOT NULL,
        ComplexityMultiplier DECIMAL(9,2) NOT NULL,
        RiskReservePercent DECIMAL(9,2) NOT NULL,
        Mode INT NOT NULL,
        CreatedAt DATETIME2 NOT NULL,
        KiloLinesOfCode DECIMAL(18,2) NOT NULL,
        EffortPersonMonths DECIMAL(18,2) NOT NULL,
        DurationMonths DECIMAL(18,2) NOT NULL,
        SuggestedTeamSize DECIMAL(18,2) NOT NULL,
        BaseCost DECIMAL(18,2) NOT NULL,
        RiskReserveAmount DECIMAL(18,2) NOT NULL,
        TotalCost DECIMAL(18,2) NOT NULL
    );
END
GO
