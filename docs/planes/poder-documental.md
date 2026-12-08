# Plan Maestro — Módulo Poder Documental (Suite iCalidad)

> **Estado:** Aprobado para ejecución · **Versión base del repo:** `v1.8.1`  
> **Propósito:** Directriz arquitectónica y funcional para que el equipo de desarrollo construya de forma incremental, consistente y testeable el módulo **Poder Documental (Control de Documentos)** de la suite **iCalidad**.

---

## 1. Arquitectura de la Suite y Convenciones del Equipo

La suite **iCalidad** sigue una arquitectura **Modular Monolith** (Clean Architecture en `.NET 9` + App Router en `Next.js 16` + Tailwind CSS v4 centralizado):

- **Core (`iCalidad`):** Gerencias, Departamentos, Puestos, Empleados, Roles, Menú Dinámico, Normativas, Requisitos y Procesos.
- **Módulos de la Suite:**
  1. **Poder Documental** *(este documento)* → BD `Doc_*` · Frontend `/icalidad/documentos/*` · API `/api/documentos/*`
  2. **AuditAction** *(Auditorías y Acciones)* → BD `Aud_*` / `Acc_*`
  3. **CalEQ** *(Calibración de Equipos)*
  4. **Personal Competente** *(Capacitación y Competencias)*

### Reglas de Colaboración para Desarrolladores
1. **Cero acceso directo a SQL Server desde Frontend:** toda consulta y mutación pasa por `.NET 9 WebAPI` vía `apiFetch` con JWT Bearer.
2. **Triggers SQL Server:** en toda configuración Fluent API (`IEntityTypeConfiguration<T>`), incluir `tb => tb.UseSqlOutputClause(false)` para evitar conflictos con triggers legados.
3. **Estilos centralizados (Tailwind v4):** usar exclusivamente los tokens de `frontend/app/globals.css` y los componentes base (`Card`, `Input`, `Button`, `Label`, `DataTable`, `TableSkeleton`). Evitar estilos inline ad-hoc y `router.back()` en botones *Cancelar* (siempre usar `router.push('/icalidad/...')`).
4. **Pruebas unitarias obligatorias (xUnit):** cada servicio en `iCalidad.Application` debe incluir su suite `*ServiceTests` en `iCalidad.UnitTests` cubriendo casos felices, validaciones de negocio y regresiones.
5. **Flujo de ramas:** desarrollar en `developer` (o ramas `feature/pd-*` hacia `developer`), validar en el ambiente de desarrollo y promover a `main` con versionamiento y actualización de `CHANGELOG.md`.
6. **Deuda técnica detectada (Paginación en catálogos Core):** normalizar `pageNumber` (`>= 1`) y `pageSize` (`1..100`) en los servicios `GetPagedAsync` de los catálogos Core existentes (Gerencias, Departamentos, Puestos, Empleados, Normativas, Requisitos, Procesos), replicando el patrón aplicado en `TipoDocumentoService`.

---

## 2. Esquema Base en SQL Server (`Doc_*`)

Catálogos y tablas reales verificados en `iCalidadDev`:

- **`Doc_TEstatusSolicitud`:** `1 = Proceso`, `2 = Aceptada`, `3 = Rechazada`.
- **`Doc_TTipoSolicitud`:** `1 = Nuevo Documento`, `2 = Inactivación`, `3 = Modificación`, `4 = Remisión`.
- **`Doc_TEstatusDocumento`:** `1 = Elaboración`, `3 = Distribuido`, `4 = Implementado`, `5 = Revisión`, `7 = Baja`.
- **`Doc_TActividadFirma`:** `1 = Elaboración`, `2 = Revisión Forma`, `3 = Revisión Técnica`, `4 = Revisión`, `5 = Autorización`.
- **`Doc_TTipoDocumento`:** 20 columnas con reglas de codificación, revisión, clasificación y permisos (`Registro`, `DocumentoExterno`, `DocumentoEsp`, `Imprimir`, `GuardarComo`, `CodigoLibre`, `CodigoDependiente`, `CodigoPadre`, `TiempoRevisionLimite`, `Proceso`, `NumeroRevisionInicial`, `IdRevisionTecnica`, estatus y auditoría).

---

## 3. Decisiones Técnicas y Sustento Normativo Aprobados

### 3.1 Generación Asistida de PDF para Distribución e Implementación
- Al almacenar el binario editable (`.docx`, `.xlsx`, `.pptx`) en un volumen persistente detrás de `IFileStorageService`, el sistema **asiste automáticamente** al usuario convirtiendo el archivo a **PDF** en el servidor (ej. LibreOffice headless en contenedor) antes de pasar a `Distribuido (3)` / `Implementado (4)`.
- El responsable/administrador podrá **previsualizar el PDF generado** (y, en casos de formatos complejos, subir un PDF maquetado equivalente si lo requiere).
- **Control de uso por Tipo de Documento:**
  - Documentos normativos/procedimientos (`Imprimir = false`, `GuardarComo = false`): visor controlado de solo lectura con marca de agua (*Copia Controlada · Usuario · Fecha · Rev. X*).
  - Formatos y registros operativos (`Registro = true` o `Imprimir = true` / `GuardarComo = true`): se habilita impresión o descarga controlada según las banderas configuradas en `Doc_TTipoDocumento`.
- **Inmutabilidad:** cada revisión (`0`, `1`, `2`...) conserva tanto su archivo editable histórico como su PDF publicado con hash SHA-256 sin sobrescribir revisiones anteriores.

### 3.2 Firma Electrónica con Re-autenticación y Fundamento ISO
Para aprobar o rechazar en cualquier etapa del flujo de firmas (`Doc_TFirma`), el sistema exigirá **re-ingreso de la contraseña de sesión del usuario** y registrará `IdEmpleado`, `FechaFirma` (UTC), etapa (`IdActividadFirma`), dirección IP y huella SHA-256 del documento firmado (`Doc_TFirmaHistorial` / `Doc_RFirmaRechazo`).

**Sustento normativo:**
- **ISO 9001:2015 — Cláusula 7.5.2 (Creación y actualización):** exige asegurar la *revisión y aprobación apropiada* de la información documentada respecto a su conveniencia y adecuación antes de su liberación.
- **ISO 9001:2015 — Cláusula 7.5.3 (Control de la información documentada):** exige controlar la distribución, acceso, recuperación, uso, control de cambios (versiones) y protección contra pérdida de integridad o uso inadecuado.
- **Buenas prácticas de firma electrónica (ISO/IEC 27001 · 21 CFR Part 11 como referencia QMS):** la re-autenticación en el acto de firma evita suplantaciones en sesiones abiertas (equipos compartidos), garantiza el principio de **no repudio** y vincula criptográficamente la aprobación con la versión exacta del binario revisado.
- **Matriz viva de cumplimiento:** el detalle cláusula por cláusula de cómo cada proceso implementado cumple con ISO 9001:2015 se mantiene en [`docs/cumplimiento-iso-9001.md`](../cumplimiento-iso-9001.md).

---

## 4. Plan de Implementación por Fases

```mermaid
flowchart LR
    PD1["PD-1: Tipos de Documentos"] --> PD2["PD-2: Solicitudes y Aprobación Admin"]
    PD2 --> PD3["PD-3: Binarios y PDF Asistido"]
    PD3 --> PD4["PD-4: Flujo de Firmas (ISO) y Versionado"]
    PD4 --> PD5["PD-5: Carpetas Virtuales y Consulta"]
    PD5 --> PD6["PD-6: Capacitación / Implementado"]
    PD6 --> PD7["PD-7: Lista Maestra y Reportes"]
```

---

### Fase PD-1: Catálogo de Tipos de Documentos (`Doc_TTipoDocumento`) — Completada ✅ (`v1.9.0`)
**Objetivo:** Implementar el CRUD completo de Tipos de Documentos exponiendo todas las reglas de negocio de la tabla `Doc_TTipoDocumento`.

- **Backend (`.NET 9`):**
  - `Domain`: Entidad `TipoDocumento` y entidades base `Documento` (`Doc_TDocumento`) y `SolicitudDocumento` (`Doc_TSolicitud`).
  - `Infrastructure`: `TipoDocumentoConfiguration`, `DocumentoConfiguration` y `SolicitudDocumentoConfiguration` (`tb.UseSqlOutputClause(false)`) registrados en `ApplicationDbContext`.
  - `Application`: `TipoDocumentoDtos.cs`, `ITipoDocumentoService` y `TipoDocumentoService` (paginación normalizada con `TotalPages`, búsqueda, ordenamiento, unicidad de `ClaveTipoDocumento` y `NombreTipoDocumento`, validación explícita de dependencias en `Doc_TDocumento`/`Doc_TSolicitud` al eliminar, auditoría JWT).
  - `WebAPI`: `TiposDocumentosController` en `/api/documentos/tipos` (`GET /`, `GET /list`, `GET /{id}`, `POST /`, `PUT /{id}`, `DELETE /{id}`).
- **Frontend (`Next.js 16`):**
  - Rutas `/icalidad/documentos/tipos`, `/icalidad/documentos/tipos/create` y `/icalidad/documentos/tipos/[id]/edit`.
  - Formulario organizado en 4 secciones desacopladas (SOLID) con descripciones:
    1. *Datos Generales* (`ClaveTipoDocumento`, `NombreTipoDocumento`, `IdEstatusTipoDocumento`).
    2. *Reglas de Codificación* (`CodigoLibre`, `CodigoDependiente`, `CodigoPadre`, `NumeroRevisionInicial`).
    3. *Control de Distribución y Revisión* (`TiempoRevisionLimite`, `Imprimir`, `GuardarComo`, `IdRevisionTecnica`).
    4. *Clasificación* (`Registro`, `DocumentoExterno`, `DocumentoEsp`, `Proceso`).
  - Alta/actualización de la ruta `/icalidad/documentos/tipos` en `Gen_TMenu` versionada en `docs/sql/pd-1-menu-tipos-documentos.sql`.
- **Pruebas Unitarias (`TipoDocumentoServiceTests` — 18 pruebas):**
  - Alta exitosa con auditoría y valores por defecto.
  - Rechazo por clave/nombre duplicado, espacios en blanco y rangos inválidos (`TiempoRevisionLimite`, `IdRevisionTecnica`).
  - Actualización completa de banderas, validaciones y estatus.
  - Bloqueo de eliminación si existen documentos o solicitudes asociadas.
  - Paginación normalizada y cálculo de `TotalPages`.
- **Criterios de Aceptación:**
  - [x] CRUD completo en Light y Dark Mode sin `mssql` en frontend.
  - [x] Botón *Cancelar* redirige a `/icalidad/documentos/tipos`.
  - [x] `dotnet test` 100% en verde (59/59) y `tsc --noEmit` sin errores.

---

### Fase PD-2: Solicitudes de Documentos y Bandeja del Administrador — Completada ✅ (`v1.10.0`)
**Objetivo:** Gestionar solicitudes de *Nuevo Documento (1)*, *Inactivación (2)*, *Modificación (3)* y *Remisión (4)* (`Doc_TSolicitud`, `Doc_RSolicitudPuesto`, `Doc_RSolicitudFirma`).

- **Alcance implementado:**
  - Roles estrictos por bandeja: `IdRol = 7` (*Poder Documental Usuario*) para "Mis Solicitudes" y alta; `IdRol = 2` (*Poder Documental Administrador*) para "Solicitudes por Atender (Admin)", aprobación, rechazo y configuración.
  - Enfoque híbrido de firmas: auto-asignación de `Revisión Forma (Rol 10)` y `Revisión Técnica (Rol 11, si TipoDocumento.IdRevisionTecnica > 0)` en el alta, con opción para que el Administrador confirme en 1 clic o reasigne firmantes al aprobar.
  - Al **Aceptar** *Nuevo Documento (1)*: crea `Doc_TDocumento` en `Elaboración (1)` con `RevisionDocumento = NumeroRevisionInicial` (o `0`), asigna `NumeroDocumento` y materializa `Doc_TFirma`.
  - Al **Aceptar** *Modificación (3)*: archiva firmas previas en `Doc_TFirmaHistorial`, pasa `Doc_TDocumento` a `Revisión (5)` (respaldando `IdEstatusDocumentoAnterior`) y reinicia/materializa `Doc_TFirma`.
  - Al **Aceptar** *Inactivación (2)*: pasa `Doc_TDocumento` a `Baja (7)` respaldando `IdEstatusDocumentoAnterior` (ignorando el campo legado `Cancelado`).
  - *Remisión (4)* configurable mediante `Doc_TConfiguracionDocumento.AutoAprobarRemision` (switch en bandeja Admin).
  - Rechazo con columna dedicada `Doc_TSolicitud.MotivoRechazo` preservando `Observacion` original.
  - Notificaciones por correo vía `IEmailService` (MailKit) en creación, aprobación, asignación de elaborador y rechazo.
  - Scripts SQL idempotentes en `docs/sql/pd-2-solicitudes.sql` y `docs/sql/pd-2-menu-solicitudes.sql`.
- **Pruebas Unitarias (`SolicitudServiceTests` — 10 pruebas):** alta híbrida con/sin revisión técnica, validaciones, aprobación (creación con ajuste de firmas, modificación con archivado de historial, inactivación a Baja, remisión manual y auto-aprobada), rechazo con motivo obligatorio preservando observación, bloqueo de doble solicitud activa y validación estricta de roles/propiedad.
- **Criterios de Aceptación:**
  - [x] Bandejas diferenciadas: "Mis Solicitudes" (`/icalidad/documentos/solicitudes`) y "Solicitudes por Atender (Admin)" (`/icalidad/documentos/solicitudes/admin`).
  - [x] Correos enviados en creación, aprobación y rechazo.
  - [x] `dotnet test` 100% en verde (69/69) y `tsc --noEmit` sin errores.

---

### Fase PD-3: Almacenamiento Seguro de Binarios y Generación Asistida de PDF
**Objetivo:** Gestionar carga/descarga protegida de archivos electrónicos (`Word`, `Excel`, `PowerPoint`, `PDF`), versionamiento inmutable y generación asistida de PDF para distribución.

- **Alcance:**
  - `IFileStorageService` con almacenamiento en volumen Docker (`/app/storage/documentos/{IdDocumento}/rev_{N}/`).
  - Validación de formatos permitidos (`Doc_TFormatoArchivo`), tamaño y cálculo de hash SHA-256.
  - Subida habilitada **exclusivamente** en `Elaboración (1)` o `Revisión (5)` para el responsable asignado.
  - Generación automática de PDF (LibreOffice headless) con vista previa antes de distribución y opción de cargar PDF maquetado para formatos especiales.
- **Pruebas Unitarias (`DocumentoArchivoServiceTests`):** bloqueo en `Distribuido`/`Implementado`, validación de responsable, validación de formato y preservación de revisiones previas.

---

### Fase PD-4: Motor de Flujo de Firmas (Re-autenticación ISO) e Incremento de Revisión
**Objetivo:** Orquestar el flujo `Elaboración → Revisión Forma → Revisión Técnica → Revisión → Autorización` con firma electrónica reforzada y actualización automática de versión.

- **Alcance:**
  - Bandeja **"Mis Firmas Pendientes"** con indicador visual (*Stepper*) del progreso.
  - Re-autenticación por contraseña al firmar/aprobar, registrando `Doc_TFirma` + `Doc_TFirmaHistorial` + hash del binario.
  - Rechazo con comentario obligatorio (`Doc_RFirmaRechazo`) devolviendo turno a Elaboración con notificación por correo.
  - Al firmar el último Autorizador:
    - Creación (`Elaboración`): confirma `RevisionDocumento = 0` (o inicial) y pasa a **`Distribuido (3)`**.
    - Modificación (`Revisión`): incrementa automáticamente **`RevisionDocumento + 1`** (`0 → 1 → 2...`), archiva revisión anterior y pasa a **`Distribuido (3)`**.
    - Actualiza automáticamente permisos en **Carpeta Virtual** para los puestos asignados.
- **Pruebas Unitarias (`FlujoFirmaServiceTests`):** orden estricto de etapas, múltiples firmantes por etapa, rechazo con devolución, validación de contraseña incorrecta y regla de incremento de revisión (`0 → 1 → 2`).

---

### Fase PD-5: Carpetas Virtuales, Distribución y Consulta Controlada
**Objetivo:** Administrar `Doc_TCarpeta`, `Doc_RDocumentoCarpeta`, `Doc_RDocumentoPuesto` y la consulta solo lectura para usuarios finales.

- **Alcance:**
  - CRUD de Carpetas Virtuales y asignación de puestos/documentos.
  - Vista **"Consulta de Documentos"** filtrada por los puestos del empleado autenticado (`Gen_REmpleadoPuesto`) mostrando solo `Distribuido (3)` e `Implementado (4)`.
  - Visor PDF controlado con marca de agua y respeto de `Imprimir` / `GuardarComo` según `Doc_TTipoDocumento`.
  - Consulta de **Documentos Obsoletos (`Baja (7)`)** restringida a Administradores/Auditores.
- **Pruebas Unitarias (`CarpetaConsultaServiceTests`):** aislamiento por puesto y ocultamiento de documentos no vigentes.

---

### Fase PD-6: Capacitación / Evaluaciones y Paso a Implementado
**Objetivo:** Gestionar el subproceso de capacitación/evaluación (`Doc_TExamen`, `Doc_RExamenEmpleado`) para transicionar documentos de `Distribuido (3)` a `Implementado (4)`.

- **Alcance:**
  - Exámenes en línea cuando `AplicaExamen = true` y confirmación de lectura cuando no aplica examen.
  - Seguimiento de cumplimiento por empleado/puesto y transición a **`Implementado (4)`** registrando `FechaAplicacion`.
- **Pruebas Unitarias (`EvaluacionDocumentoServiceTests`):** cálculo de calificación, umbral de aprobación y cambio de estatus a `Implementado (4)`.

---

### Fase PD-7: Lista Maestra y Reportes Ejecutivos
**Objetivo:** Sustituir los reportes `.rdlc` legados por vistas interactivas con filtros avanzados y exportación PDF/Excel.

- **Reportes:** Lista Maestra de Documentos vigentes, Documentos próximos a revisión / vencidos (`TiempoRevisionLimite`), Documentos en revisión, Historial de cambios y Cumplimiento de evaluaciones.
