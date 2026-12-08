-- Fase PD-2: Actualización de menú para Solicitudes de Documentos (Poder Documental)
-- Script idempotente para ejecutar al promover a otros ambientes (Dev / QA / Producción).

-- Bandeja de Administrador (IdRol = 2)
UPDATE dbo.Gen_TMenu
SET URL = '/icalidad/documentos/solicitudes/admin'
WHERE IdMenu = 12;

-- Mis Solicitudes (IdRol = 7)
UPDATE dbo.Gen_TMenu
SET URL = '/icalidad/documentos/solicitudes'
WHERE IdMenu = 31;

-- Accesos directos a Nueva Solicitud por tipo (IdRol = 7)
UPDATE dbo.Gen_TMenu
SET URL = '/icalidad/documentos/solicitudes/create?tipo=1'
WHERE IdMenu = 47;

UPDATE dbo.Gen_TMenu
SET URL = '/icalidad/documentos/solicitudes/create?tipo=3'
WHERE IdMenu = 54;

UPDATE dbo.Gen_TMenu
SET URL = '/icalidad/documentos/solicitudes/create?tipo=2'
WHERE IdMenu = 55;
GO
