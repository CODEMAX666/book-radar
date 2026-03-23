-- =============================================
-- Script: CreateDatabase.sql
-- Descripcion: Crea la base de datos BookRadarDB
--              y la tabla HistorialBusquedas con
--              sus constraints e indices.
-- =============================================

USE master;
GO

-- Crear la base de datos si no existe
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'BookRadarDB')
BEGIN
    CREATE DATABASE BookRadarDB;
    PRINT 'Base de datos BookRadarDB creada exitosamente.';
END
ELSE
BEGIN
    PRINT 'La base de datos BookRadarDB ya existe.';
END
GO

USE BookRadarDB;
GO

-- Crear la tabla HistorialBusquedas
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[HistorialBusquedas]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[HistorialBusquedas] (
        [Id]               INT            IDENTITY(1,1) NOT NULL,
        [Autor]            NVARCHAR(200)  NOT NULL,
        [Titulo]           NVARCHAR(500)  NOT NULL,
        [AnioPublicacion]  INT            NULL,
        [Editorial]        NVARCHAR(500)  NULL,
        [FechaConsulta]    DATETIME2(7)   NOT NULL DEFAULT GETDATE(),

        CONSTRAINT [PK_HistorialBusquedas] PRIMARY KEY CLUSTERED ([Id] ASC),

        CONSTRAINT [CK_HistorialBusquedas_AnioPublicacion]
            CHECK ([AnioPublicacion] IS NULL OR [AnioPublicacion] > 0),

        CONSTRAINT [CK_HistorialBusquedas_Autor_NoVacio]
            CHECK (LEN(LTRIM(RTRIM([Autor]))) > 0)
    );

    PRINT 'Tabla HistorialBusquedas creada exitosamente.';
END
ELSE
BEGIN
    PRINT 'La tabla HistorialBusquedas ya existe.';
END
GO

-- Indice no agrupado en Autor para busquedas rapidas por autor
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = N'IX_HistorialBusquedas_Autor' AND object_id = OBJECT_ID(N'[dbo].[HistorialBusquedas]'))
BEGIN
    CREATE NONCLUSTERED INDEX [IX_HistorialBusquedas_Autor]
        ON [dbo].[HistorialBusquedas] ([Autor] ASC);

    PRINT 'Indice IX_HistorialBusquedas_Autor creado exitosamente.';
END
GO

-- Indice no agrupado en FechaConsulta para consultas cronologicas
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = N'IX_HistorialBusquedas_FechaConsulta' AND object_id = OBJECT_ID(N'[dbo].[HistorialBusquedas]'))
BEGIN
    CREATE NONCLUSTERED INDEX [IX_HistorialBusquedas_FechaConsulta]
        ON [dbo].[HistorialBusquedas] ([FechaConsulta] DESC);

    PRINT 'Indice IX_HistorialBusquedas_FechaConsulta creado exitosamente.';
END
GO

PRINT '=== Script CreateDatabase.sql ejecutado correctamente ===';
GO
