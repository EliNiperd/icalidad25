-- Fase PD-2: Actualización de menú e iconos (lucide-react) para Poder Documental / Solicitudes
-- Script idempotente para ejecutar en Dev / QA / Producción.

-- 1. Iconos lucide-react para el árbol moderno de Poder Documental (IdMenu = 150)
UPDATE dbo.Gen_TMenu
SET Icono = 'Files'
WHERE IdMenu = 150;

UPDATE dbo.Gen_TMenu
SET URL = '/icalidad/documentos/tipos',
    Icono = 'FileCog'
WHERE IdMenu = 11;

-- 2. Localizar el nodo contenedor "Solicitudes" bajo Poder Documental (IdMenuPadre = 150)
DECLARE @IdSolicitudes INT;
SELECT TOP 1 @IdSolicitudes = IdMenu
FROM dbo.Gen_TMenu
WHERE IdMenuPadre = 150
  AND Menu LIKE N'%Solicitud%';

IF @IdSolicitudes IS NOT NULL
BEGIN
    -- El contenedor Solicitudes se mantiene sin URL para desplegar sus submenús
    UPDATE dbo.Gen_TMenu
    SET URL = NULL,
        Icono = 'ClipboardList',
        IdEstatusMenu = 1
    WHERE IdMenu = @IdSolicitudes;

    -- Mis Solicitudes (Rol 7 - hoja navegable)
    UPDATE dbo.Gen_TMenu
    SET Menu = N'Mis Solicitudes',
        URL = '/icalidad/documentos/solicitudes',
        IdMenuPadre = @IdSolicitudes,
        IdRol = 7,
        Icono = 'ClipboardList',
        IdEstatusMenu = 1,
        OrdenMenu = 1
    WHERE IdMenu = 31;

    -- Accesos directos a Nueva Solicitud por tipo (Rol 7 - hojas navegables)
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

    -- Bandeja de Administrador (Rol 2 - hoja navegable)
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
GO
