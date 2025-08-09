USE BookRadarDb;
GO

IF OBJECT_ID(N'dbo.Historial_Insert', N'P') IS NOT NULL
    DROP PROCEDURE dbo.Historial_Insert;
GO

CREATE PROCEDURE dbo.Historial_Insert
    @Autor NVARCHAR(200),
    @Titulo NVARCHAR(400),
    @AnioPublicacion INT = NULL,
    @Editorial NVARCHAR(200) = NULL,
    @FechaConsulta DATETIME2
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.HistorialBusqueda (Autor, Titulo, AnioPublicacion, Editorial, FechaConsulta)
    VALUES (@Autor, @Titulo, @AnioPublicacion, @Editorial, @FechaConsulta);
END
GO

IF OBJECT_ID(N'dbo.Historial_Top', N'P') IS NOT NULL
    DROP PROCEDURE dbo.Historial_Top;
GO

CREATE PROCEDURE dbo.Historial_Top
    @Top INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP (@Top) *
    FROM dbo.HistorialBusqueda WITH (NOLOCK)
    ORDER BY FechaConsulta DESC;
END
GO

-- Índices sugeridos
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes WHERE name = 'IX_HistorialBusqueda_Autor_Titulo_Fecha' AND object_id = OBJECT_ID('dbo.HistorialBusqueda')
)
BEGIN
    CREATE INDEX IX_HistorialBusqueda_Autor_Titulo_Fecha
    ON dbo.HistorialBusqueda (Autor, Titulo, FechaConsulta DESC);
END
GO


