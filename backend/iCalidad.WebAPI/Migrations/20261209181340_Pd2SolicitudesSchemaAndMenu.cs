using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace iCalidad.WebAPI.Migrations
{
    /// <inheritdoc />
    public partial class Pd2SolicitudesSchemaAndMenu : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // 1. Esquema PD-2: MotivoRechazo en Doc_TSolicitud y AutoAprobarRemision en Doc_TConfiguracionDocumento
            migrationBuilder.Sql(@"
IF COL_LENGTH('dbo.Doc_TSolicitud', 'MotivoRechazo') IS NULL
BEGIN
    ALTER TABLE dbo.Doc_TSolicitud
    ADD MotivoRechazo NVARCHAR(1000) NULL;
END

IF COL_LENGTH('dbo.Doc_TConfiguracionDocumento', 'AutoAprobarRemision') IS NULL
BEGIN
    ALTER TABLE dbo.Doc_TConfiguracionDocumento
    ADD AutoAprobarRemision BIT NOT NULL
        CONSTRAINT DF_Doc_TConfiguracionDocumento_AutoAprobarRemision DEFAULT (0);
END

IF NOT EXISTS (SELECT 1 FROM dbo.Doc_TConfiguracionDocumento)
BEGIN
    INSERT INTO dbo.Doc_TConfiguracionDocumento (IdConfiguracionDocumento, CalificacionAprobatoria, VigenciaDocumento, AutoAprobarRemision)
    VALUES (1, 80, 365, 0);
END
");

            // 2. Menú PD-2 e iconos lucide-react bajo Poder Documental (IdMenu = 150)
            migrationBuilder.Sql(@"
UPDATE dbo.Gen_TMenu
SET Icono = 'Files'
WHERE IdMenu = 150;

UPDATE dbo.Gen_TMenu
SET URL = '/icalidad/documentos/tipos',
    Icono = 'FileCog'
WHERE IdMenu = 11;

DECLARE @IdSolicitudes INT;
SELECT TOP 1 @IdSolicitudes = IdMenu
FROM dbo.Gen_TMenu
WHERE IdMenuPadre = 150
  AND Menu LIKE N'%Solicitud%';

IF @IdSolicitudes IS NOT NULL
BEGIN
    UPDATE dbo.Gen_TMenu
    SET URL = NULL,
        Icono = 'ClipboardList',
        IdEstatusMenu = 1
    WHERE IdMenu = @IdSolicitudes;

    UPDATE dbo.Gen_TMenu
    SET Menu = N'Mis Solicitudes',
        URL = '/icalidad/documentos/solicitudes',
        IdMenuPadre = @IdSolicitudes,
        IdRol = 7,
        Icono = 'ClipboardList',
        IdEstatusMenu = 1,
        OrdenMenu = 1
    WHERE IdMenu = 31;

    UPDATE dbo.Gen_TMenu
    SET Menu = N'Solicitud Alta',
        URL = '/icalidad/documentos/solicitudes/create?tipo=1',
        IdMenuPadre = @IdSolicitudes,
        IdRol = 7,
        Icono = 'FilePlus2',
        IdEstatusMenu = 1,
        OrdenMenu = 2
    WHERE IdMenu = 47;

    UPDATE dbo.Gen_TMenu
    SET Menu = N'Solicitud Modificación',
        URL = '/icalidad/documentos/solicitudes/create?tipo=3',
        IdMenuPadre = @IdSolicitudes,
        IdRol = 7,
        Icono = 'FileEdit',
        IdEstatusMenu = 1,
        OrdenMenu = 3
    WHERE IdMenu = 54;

    UPDATE dbo.Gen_TMenu
    SET Menu = N'Solicitud Inactivar',
        URL = '/icalidad/documentos/solicitudes/create?tipo=2',
        IdMenuPadre = @IdSolicitudes,
        IdRol = 7,
        Icono = 'FileX2',
        IdEstatusMenu = 1,
        OrdenMenu = 4
    WHERE IdMenu = 55;

    UPDATE dbo.Gen_TMenu
    SET Menu = N'Solicitudes Admin',
        URL = '/icalidad/documentos/solicitudes/admin',
        IdMenuPadre = @IdSolicitudes,
        IdRol = 2,
        Icono = 'ClipboardCheck',
        IdEstatusMenu = 1,
        OrdenMenu = 5
    WHERE IdMenu = 12;
END
");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
IF COL_LENGTH('dbo.Doc_TConfiguracionDocumento', 'AutoAprobarRemision') IS NOT NULL
BEGIN
    IF OBJECT_ID('dbo.DF_Doc_TConfiguracionDocumento_AutoAprobarRemision', 'D') IS NOT NULL
        ALTER TABLE dbo.Doc_TConfiguracionDocumento DROP CONSTRAINT DF_Doc_TConfiguracionDocumento_AutoAprobarRemision;

    ALTER TABLE dbo.Doc_TConfiguracionDocumento DROP COLUMN AutoAprobarRemision;
END

IF COL_LENGTH('dbo.Doc_TSolicitud', 'MotivoRechazo') IS NOT NULL
BEGIN
    ALTER TABLE dbo.Doc_TSolicitud DROP COLUMN MotivoRechazo;
END
");
        }
    }
}
