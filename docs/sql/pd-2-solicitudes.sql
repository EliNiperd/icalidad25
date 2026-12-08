-- Fase PD-2: Evolución de esquema para Solicitudes de Documentos (Poder Documental)
-- Script idempotente para ejecutar en Dev / QA / Producción.

-- 1. Columna MotivoRechazo en Doc_TSolicitud (preserva Observacion original del solicitante)
IF COL_LENGTH('dbo.Doc_TSolicitud', 'MotivoRechazo') IS NULL
BEGIN
    ALTER TABLE dbo.Doc_TSolicitud
    ADD MotivoRechazo NVARCHAR(1000) NULL;
END
GO

-- 2. Bandera AutoAprobarRemision en Doc_TConfiguracionDocumento
IF COL_LENGTH('dbo.Doc_TConfiguracionDocumento', 'AutoAprobarRemision') IS NULL
BEGIN
    ALTER TABLE dbo.Doc_TConfiguracionDocumento
    ADD AutoAprobarRemision BIT NOT NULL
        CONSTRAINT DF_Doc_TConfiguracionDocumento_AutoAprobarRemision DEFAULT (0);
END
GO

-- 3. Asegurar fila base de configuración si la tabla estuviera vacía
IF NOT EXISTS (SELECT 1 FROM dbo.Doc_TConfiguracionDocumento)
BEGIN
    INSERT INTO dbo.Doc_TConfiguracionDocumento (IdConfiguracionDocumento, CalificacionAprobatoria, VigenciaDocumento, AutoAprobarRemision)
    VALUES (1, 80, 365, 0);
END
GO
