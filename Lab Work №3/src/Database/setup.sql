IF DB_ID(N'BloomLab3') IS NULL
    CREATE DATABASE BloomLab3;
GO
USE BloomLab3;
GO
SET XACT_ABORT ON;
BEGIN TRANSACTION;

CREATE TABLE dbo.BloomLevels (
    Id tinyint NOT NULL CONSTRAINT PK_BloomLevels PRIMARY KEY,
    Name nvarchar(60) NOT NULL CONSTRAINT UQ_BloomLevels_Name UNIQUE,
    CONSTRAINT CK_BloomLevels_Id CHECK (Id BETWEEN 1 AND 6)
);
CREATE TABLE dbo.ClassifiedVerbs (
    Id int IDENTITY NOT NULL CONSTRAINT PK_ClassifiedVerbs PRIMARY KEY,
    Word nvarchar(100) NOT NULL,
    LevelId tinyint NOT NULL CONSTRAINT FK_ClassifiedVerbs_Level REFERENCES dbo.BloomLevels(Id),
    CONSTRAINT UQ_ClassifiedVerbs_Word_Level UNIQUE (Word, LevelId)
);
CREATE TABLE dbo.ObjectTerms (
    Id int IDENTITY NOT NULL CONSTRAINT PK_ObjectTerms PRIMARY KEY,
    Text nvarchar(100) NOT NULL CONSTRAINT UQ_ObjectTerms_Text UNIQUE
);
CREATE TABLE dbo.ObjectAllowedLevels (
    ObjectId int NOT NULL CONSTRAINT FK_ObjectAllowedLevels_Object REFERENCES dbo.ObjectTerms(Id),
    LevelId tinyint NOT NULL CONSTRAINT FK_ObjectAllowedLevels_Level REFERENCES dbo.BloomLevels(Id),
    CONSTRAINT PK_ObjectAllowedLevels PRIMARY KEY (ObjectId, LevelId)
);
CREATE TABLE dbo.StopPhrases (
    Id int IDENTITY NOT NULL CONSTRAINT PK_StopPhrases PRIMARY KEY,
    Text nvarchar(100) NOT NULL CONSTRAINT UQ_StopPhrases_Text UNIQUE
);

INSERT INTO dbo.BloomLevels (Id, Name) VALUES
(1, N'Запоминание'), (2, N'Понимание'), (3, N'Применение'),
(4, N'Анализ'), (5, N'Оценивание'), (6, N'Создание');
INSERT INTO dbo.ClassifiedVerbs (Word, LevelId) VALUES
(N'перечислить', 1), (N'объяснить', 2), (N'применить', 3),
(N'анализировать', 4), (N'сравнить', 4), (N'оценить', 5),
(N'создать', 6), (N'сравнить', 5);
INSERT INTO dbo.ObjectTerms (Text) VALUES (N'данные'), (N'модель'), (N'набор данных');
INSERT INTO dbo.ObjectAllowedLevels (ObjectId, LevelId)
SELECT terms.Id, allowed.LevelId
FROM dbo.ObjectTerms AS terms
JOIN (VALUES (N'данные', 4), (N'данные', 5), (N'модель', 6), (N'набор данных', 4))
    AS allowed(Text, LevelId) ON terms.Text = allowed.Text;
INSERT INTO dbo.StopPhrases (Text) VALUES (N'студент должен'), (N'знать'), (N'понимать');

COMMIT TRANSACTION;
GO
