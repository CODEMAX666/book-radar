-- =============================================
-- Script: StoredProcedures.sql
-- Descripcion: Stored Procedures para el modulo
--              de busqueda de libros de BookRadar.
-- =============================================

USE BookRadarDB;
GO

-- =============================================
-- Tipo de tabla definido por el usuario para
-- inserciones por lote (batch insert)
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.types WHERE is_table_type = 1 AND name = N'TipoLibroBusqueda')
BEGIN
    CREATE TYPE [dbo].[TipoLibroBusqueda] AS TABLE
    (
        [Titulo]           NVARCHAR(500)  NOT NULL,
        [AnioPublicacion]  INT            NULL,
        [Editorial]        NVARCHAR(500)  NULL
    );
    PRINT 'Tipo de tabla TipoLibroBusqueda creado exitosamente.';
END
GO

-- =============================================
-- SP: sp_InsertarBusqueda
-- Descripcion: Inserta un registro individual
--              en el historial de busquedas.
-- =============================================
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[sp_InsertarBusqueda]') AND type in (N'P'))
    DROP PROCEDURE [dbo].[sp_InsertarBusqueda];
GO

CREATE PROCEDURE [dbo].[sp_InsertarBusqueda]
    @Autor           NVARCHAR(200),
    @Titulo          NVARCHAR(500),
    @AnioPublicacion INT = NULL,
    @Editorial       NVARCHAR(500) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO [dbo].[HistorialBusquedas] ([Autor], [Titulo], [AnioPublicacion], [Editorial], [FechaConsulta])
    VALUES (@Autor, @Titulo, @AnioPublicacion, @Editorial, GETDATE());

    SELECT SCOPE_IDENTITY() AS NuevoId;
END
GO

PRINT 'Stored Procedure sp_InsertarBusqueda creado exitosamente.';
GO

-- =============================================
-- SP: sp_InsertarBusquedaLote
-- Descripcion: Inserta multiples resultados de
--              busqueda en una sola operacion
--              usando un Table-Valued Parameter.
-- =============================================
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[sp_InsertarBusquedaLote]') AND type in (N'P'))
    DROP PROCEDURE [dbo].[sp_InsertarBusquedaLote];
GO

CREATE PROCEDURE [dbo].[sp_InsertarBusquedaLote]
    @Autor   NVARCHAR(200),
    @Libros  [dbo].[TipoLibroBusqueda] READONLY
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @FechaActual DATETIME2(7) = GETDATE();

    INSERT INTO [dbo].[HistorialBusquedas] ([Autor], [Titulo], [AnioPublicacion], [Editorial], [FechaConsulta])
    SELECT @Autor, [Titulo], [AnioPublicacion], [Editorial], @FechaActual
    FROM @Libros;

    SELECT @@ROWCOUNT AS FilasInsertadas;
END
GO

PRINT 'Stored Procedure sp_InsertarBusquedaLote creado exitosamente.';
GO

-- =============================================
-- SP: sp_ObtenerHistorial
-- Descripcion: Obtiene el historial completo de
--              busquedas, ordenado del mas
--              reciente al mas antiguo.
-- =============================================
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[sp_ObtenerHistorial]') AND type in (N'P'))
    DROP PROCEDURE [dbo].[sp_ObtenerHistorial];
GO

CREATE PROCEDURE [dbo].[sp_ObtenerHistorial]
AS
BEGIN
    SET NOCOUNT ON;

    SELECT [Id], [Autor], [Titulo], [AnioPublicacion], [Editorial], [FechaConsulta]
    FROM [dbo].[HistorialBusquedas]
    ORDER BY [FechaConsulta] DESC;
END
GO

PRINT 'Stored Procedure sp_ObtenerHistorial creado exitosamente.';
GO

-- =============================================
-- SP: sp_VerificarBusquedaReciente
-- Descripcion: Verifica si un autor fue buscado
--              en el ultimo minuto. Retorna 1 si
--              existe una busqueda reciente, 0 si no.
-- =============================================
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[sp_VerificarBusquedaReciente]') AND type in (N'P'))
    DROP PROCEDURE [dbo].[sp_VerificarBusquedaReciente];
GO

CREATE PROCEDURE [dbo].[sp_VerificarBusquedaReciente]
    @Autor      NVARCHAR(200),
    @Resultado  BIT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT 1
        FROM [dbo].[HistorialBusquedas]
        WHERE LOWER(LTRIM(RTRIM([Autor]))) = LOWER(LTRIM(RTRIM(@Autor)))
          AND [FechaConsulta] >= DATEADD(MINUTE, -1, GETDATE())
    )
        SET @Resultado = 1;
    ELSE
        SET @Resultado = 0;
END
GO

PRINT 'Stored Procedure sp_VerificarBusquedaReciente creado exitosamente.';
GO

PRINT '=== Script StoredProcedures.sql ejecutado correctamente ===';
GO
