-- SQL Server Database Initialization Script for FinEdge Portal
IF DB_ID('FinEdgeDb') IS NULL
BEGIN
    CREATE DATABASE FinEdgeDb;
END;
GO

USE FinEdgeDb;
GO

IF OBJECT_ID('dbo.LoanApplications', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.LoanApplications (
        Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
        ApplicantName NVARCHAR(120) NOT NULL,
        ApplicantEmail NVARCHAR(180) NOT NULL,
        LoanType NVARCHAR(40) NOT NULL,
        PrincipalAmount DECIMAL(18, 2) NOT NULL,
        TenureMonths INT NOT NULL,
        AnnualInterestRate DECIMAL(5, 2) NOT NULL,
        MonthlyEmi DECIMAL(18, 2) NOT NULL,
        CreditScore INT NOT NULL,
        Status INT NOT NULL,
        ReviewerNotes NVARCHAR(500) NULL,
        CreatedAtUtc DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
        UpdatedAtUtc DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
    );

    CREATE NONCLUSTERED INDEX IX_LoanApplications_Status_CreatedAt
        ON dbo.LoanApplications (Status, CreatedAtUtc DESC)
        INCLUDE (PrincipalAmount, AnnualInterestRate);

    CREATE NONCLUSTERED INDEX IX_LoanApplications_ApplicantEmail
        ON dbo.LoanApplications (ApplicantEmail);
END;
GO

CREATE OR ALTER FUNCTION dbo.fn_CalculateMonthlyEmi (
    @Principal DECIMAL(18, 2),
    @AnnualRatePercent DECIMAL(5, 2),
    @TenureMonths INT
)
RETURNS DECIMAL(18, 2)
AS
BEGIN
    IF @TenureMonths <= 0 RETURN 0;
    IF @AnnualRatePercent <= 0 RETURN ROUND(@Principal / @TenureMonths, 2);

    DECLARE @r FLOAT = CAST(@AnnualRatePercent AS FLOAT) / 12.0 / 100.0;
    DECLARE @factor FLOAT = POWER(1.0 + @r, @TenureMonths);
    RETURN ROUND(CAST(@Principal AS FLOAT) * @r * @factor / (@factor - 1.0), 2);
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_GetPortfolioSummary
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        COUNT(*) AS TotalApplications,
        SUM(CASE WHEN Status IN (2, 4) THEN 1 ELSE 0 END) AS ApprovedCount,
        SUM(CASE WHEN Status IN (0, 1) THEN 1 ELSE 0 END) AS PendingCount,
        ISNULL(SUM(CASE WHEN Status IN (2, 4) THEN PrincipalAmount ELSE 0 END), 0) AS TotalApprovedVolume,
        ISNULL(ROUND(AVG(AnnualInterestRate), 2), 0) AS AverageInterestRate
    FROM dbo.LoanApplications;
END;
GO
