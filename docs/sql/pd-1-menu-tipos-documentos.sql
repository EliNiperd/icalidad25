-- Fase PD-1: Actualización de menú para Tipos de Documentos (Poder Documental)
-- Script idempotente para ejecutar al promover a otros ambientes (QA / Producción).

UPDATE Gen_TMenu
SET URL = '/icalidad/documentos/tipos'
WHERE IdMenu = 11;

UPDATE Gen_TMenu
SET IdRol = 2
WHERE IdMenu = 30;
