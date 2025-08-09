IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'BookRadarDb')
BEGIN
    CREATE DATABASE BookRadarDb;
END
GO

USE BookRadarDb;
GO

IF NOT EXISTS (
    SELECT 1 FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[HistorialBusqueda]') AND type in (N'U')
)
BEGIN
    CREATE TABLE [dbo].[HistorialBusqueda]
    (
        [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [Autor] NVARCHAR(200) NOT NULL,
        [Titulo] NVARCHAR(400) NOT NULL,
        [AnioPublicacion] INT NULL,
        [Editorial] NVARCHAR(200) NULL,
        [FechaConsulta] DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
    );
END
GO


