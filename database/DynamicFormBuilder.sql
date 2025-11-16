USE master;
IF DB_ID('DynamicFormBuilderDb') IS NULL
BEGIN
    CREATE DATABASE DynamicFormBuilderDb;
END
GO

ALTER DATABASE DynamicFormBuilderDb SET ANSI_NULLS ON;
ALTER DATABASE DynamicFormBuilderDb SET QUOTED_IDENTIFIER ON;
GO

USE DynamicFormBuilderDb;
GO

IF OBJECT_ID('dbo.FormFields', 'U') IS NOT NULL DROP TABLE dbo.FormFields;
IF OBJECT_ID('dbo.Forms', 'U') IS NOT NULL DROP TABLE dbo.Forms;
IF OBJECT_ID('dbo.DropdownOptions', 'U') IS NOT NULL DROP TABLE dbo.DropdownOptions;
GO

CREATE TABLE dbo.Forms
(
    FormId INT IDENTITY(1,1) PRIMARY KEY,
    Title NVARCHAR(200) NOT NULL,
    CreatedOn DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
);
GO

CREATE TABLE dbo.DropdownOptions
(
    OptionId INT IDENTITY(1,1) PRIMARY KEY,
    OptionLabel NVARCHAR(100) NOT NULL,
    OptionValue NVARCHAR(100) NOT NULL
);
GO

CREATE TABLE dbo.FormFields
(
    FieldId INT IDENTITY(1,1) PRIMARY KEY,
    FormId INT NOT NULL,
    Label NVARCHAR(200) NOT NULL,
    IsRequired BIT NOT NULL,
    DisplayOrder INT NOT NULL,
    SelectedOptionId INT NULL,
    CONSTRAINT FK_FormFields_Forms FOREIGN KEY (FormId) REFERENCES dbo.Forms(FormId) ON DELETE CASCADE,
    CONSTRAINT FK_FormFields_Options FOREIGN KEY (SelectedOptionId) REFERENCES dbo.DropdownOptions(OptionId)
);
GO

IF OBJECT_ID('dbo.spForms_Create', 'P') IS NOT NULL DROP PROCEDURE dbo.spForms_Create;
GO
CREATE PROCEDURE dbo.spForms_Create
    @Title NVARCHAR(200),
    @FormId INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.Forms (Title)
    VALUES (@Title);

    SET @FormId = SCOPE_IDENTITY();
END
GO

IF OBJECT_ID('dbo.spFormFields_Create', 'P') IS NOT NULL DROP PROCEDURE dbo.spFormFields_Create;
GO
CREATE PROCEDURE dbo.spFormFields_Create
    @FormId INT,
    @Label NVARCHAR(200),
    @IsRequired BIT,
    @DisplayOrder INT,
    @SelectedOptionId INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.FormFields (FormId, Label, IsRequired, DisplayOrder, SelectedOptionId)
    VALUES (@FormId, @Label, @IsRequired, @DisplayOrder, @SelectedOptionId);
END
GO

IF OBJECT_ID('dbo.spForms_GetById', 'P') IS NOT NULL DROP PROCEDURE dbo.spForms_GetById;
GO
CREATE PROCEDURE dbo.spForms_GetById
    @FormId INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT FormId, Title, CreatedOn
    FROM dbo.Forms
    WHERE FormId = @FormId;
END
GO

IF OBJECT_ID('dbo.spFormFields_GetByFormId', 'P') IS NOT NULL DROP PROCEDURE dbo.spFormFields_GetByFormId;
GO
CREATE PROCEDURE dbo.spFormFields_GetByFormId
    @FormId INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT f.FieldId,
           f.FormId,
           f.Label,
           f.IsRequired,
           f.DisplayOrder,
           f.SelectedOptionId,
           o.OptionId,
           o.OptionLabel,
           o.OptionValue
    FROM dbo.FormFields f
    LEFT JOIN dbo.DropdownOptions o ON f.SelectedOptionId = o.OptionId
    WHERE f.FormId = @FormId
    ORDER BY f.DisplayOrder;
END
GO

IF OBJECT_ID('dbo.spDropdownOptions_GetAll', 'P') IS NOT NULL DROP PROCEDURE dbo.spDropdownOptions_GetAll;
GO
CREATE PROCEDURE dbo.spDropdownOptions_GetAll
AS
BEGIN
    SET NOCOUNT ON;
    SELECT OptionId,
           OptionLabel,
           OptionValue
    FROM dbo.DropdownOptions
    ORDER BY OptionLabel;
END
GO

IF OBJECT_ID('dbo.spForms_GetPaged', 'P') IS NOT NULL DROP PROCEDURE dbo.spForms_GetPaged;
GO
CREATE PROCEDURE dbo.spForms_GetPaged
    @PageNumber INT,
    @PageSize INT,
    @SearchTerm NVARCHAR(200) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    WITH Filtered AS (
        SELECT FormId,
               Title,
               CreatedOn,
               ROW_NUMBER() OVER (ORDER BY CreatedOn DESC) AS RowNumber
        FROM dbo.Forms
        WHERE (@SearchTerm IS NULL OR Title LIKE '%' + @SearchTerm + '%')
    )
    SELECT FormId, Title, CreatedOn
    FROM Filtered
    WHERE RowNumber BETWEEN ((@PageNumber - 1) * @PageSize + 1) AND (@PageNumber * @PageSize)
    ORDER BY CreatedOn DESC;

    SELECT COUNT(*) AS TotalCount FROM dbo.Forms;

    SELECT COUNT(*) AS FilteredCount
    FROM dbo.Forms
    WHERE (@SearchTerm IS NULL OR Title LIKE '%' + @SearchTerm + '%');
END
GO

DELETE FROM dbo.FormFields;
DELETE FROM dbo.Forms;
DELETE FROM dbo.DropdownOptions;
INSERT INTO dbo.DropdownOptions (OptionLabel, OptionValue)
VALUES
    ('Option 1', 'option-1'),
    ('Option 2', 'option-2'),
    ('Option 3', 'option-3'),
    ('Option 4', 'option-4'),
    ('Option 5', 'option-5');
GO

DECLARE @SampleFormId INT;
EXEC dbo.spForms_Create @Title = N'Sample Travel Request', @FormId = @SampleFormId OUTPUT;
EXEC dbo.spFormFields_Create @FormId = @SampleFormId, @Label = N'Destination', @IsRequired = 1, @DisplayOrder = 1, @SelectedOptionId = 2;
EXEC dbo.spFormFields_Create @FormId = @SampleFormId, @Label = N'Priority', @IsRequired = 0, @DisplayOrder = 2, @SelectedOptionId = 4;

DECLARE @SampleFormId2 INT;
EXEC dbo.spForms_Create @Title = N'Onboarding Checklist', @FormId = @SampleFormId2 OUTPUT;
EXEC dbo.spFormFields_Create @FormId = @SampleFormId2, @Label = N'Start Month', @IsRequired = 1, @DisplayOrder = 1, @SelectedOptionId = 1;
EXEC dbo.spFormFields_Create @FormId = @SampleFormId2, @Label = N'Hardware Bundle', @IsRequired = 1, @DisplayOrder = 2, @SelectedOptionId = 3;
GO
