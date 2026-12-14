# Changelog

All notable changes to the `icalidad25` project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Planned
- Fase PD-3: Almacenamiento Seguro de Binarios y Generación Asistida de PDF (Módulo Poder Documental).
- Integración de pruebas E2E con **Playwright** para cubrir flujos críticos de seguridad y navegación en el frontend (login, rutas protegidas, menú por rol y ciclo de solicitudes).
- Normalización de parámetros de paginación (`pageNumber`, `pageSize`) en catálogos Core existentes.

## [1.10.3] - 2026-12-14

### Fixed
- **Bucle infinito `ERR_TOO_MANY_REDIRECTS` al expirar JWT de sesión**:
  - Unificación de la configuración de sesión (`useSecureCookies`, `session`, `callbacks.jwt` y `callbacks.session`) en `frontend/auth.config.ts` como única fuente de verdad compartida entre el borde (`proxy.ts`) y `auth.ts`.
  - Nueva utilidad pura `frontend/lib/utils/jwt.ts` (`decodeJwtExp`, `isJwtExpired`, `isSessionTokenExpired`) que valida tanto `customExp` como el claim `exp` del JWT del backend `.NET`.
  - Limpieza automática de cookies residuales de sesión (`authjs.session-token` / `__Secure-authjs.session-token`) en `frontend/proxy.ts` cuando la sesión ha expirado.

### Changed
- **Migración de `frontend/middleware.ts` a `frontend/proxy.ts`**:
  - Adopción de la convención oficial `proxy.ts` de Next.js 16, eliminando la advertencia de deprecación de `middleware` en compilación.
- **Pruebas Unitarias (`Vitest`)**:
  - Nuevas pruebas en `frontend/lib/utils/jwt.test.ts` y ampliación de `frontend/__tests__/auth.config.test.ts` cubriendo expiración de `customExp`, expiración de JWT del backend y sesiones incompletas (**29/29** pruebas en verde).

## [1.10.2] - 2026-12-14

### Added
- **Pruebas Unitarias en Frontend (`Vitest`)**:
  - Configuración de `vitest` (`frontend/vitest.config.mts`) con scripts `pnpm test` y `pnpm test:watch`.
  - Suite inicial enfocada en seguridad y lógica crítica: protección de rutas y redirecciones (`__tests__/auth.config.test.ts`), propagación JWT y manejo de errores en `apiFetch` (`lib/api-client.test.ts`), árbol jerárquico de menú (`lib/utils/menu-builder.test.ts`) y esquemas Zod de autenticación y tipos de documento (`lib/schemas/schemas.test.ts`) (**19/19** pruebas en verde).

## [1.10.1] - 2026-12-10

### Changed
- **Identidad Visual y Activos de Marca (`iCalidad Software Suite`)**:
  - **Iconos de aplicación y Favicon (`Next.js App Router`)**:
    - Sustitución de `frontend/app/favicon.ico` por versión multi-resolución (`16`, `32`, `48`, `64`, `256` px).
    - Adición de `frontend/app/icon.svg` (favicon vectorial) y `frontend/app/apple-icon.png` (`180x180`).
  - **Activos vectoriales y rasterizados (`frontend/public/brand/`)**:
    - Generación de isotipo (`icalidad-mark`), App Icon (`icalidad-app-icon`) y logotipos horizontales claro/oscuro (`icalidad-logo`, `icalidad-logo-dark`) en formatos `.svg` y `.png` con transparencia.
  - **Componentes UI**:
    - Actualización de `BrandLogo` con el nuevo emblema vectorial (escudo, engrane, nodos de red, `i` y palomita), variantes `inverted` y `compact`, y tipografía con acento turquesa.
    - Integración de `BrandLogo` en el encabezado del menú lateral (`SideMenu`) para estados expandido y colapsado.

## [1.10.0] - 2026-12-07

### Added
- **Módulo Poder Documental — Fase PD-2: Solicitudes de Documentos y Bandeja del Administrador**:
  - **Backend (`.NET 9` & `EF Core`, sin Stored Procedures)**:
    - Entidades y configuraciones Fluent API (`tb.UseSqlOutputClause(false)`) para `SolicitudDocumento` (`Doc_TSolicitud`), `Documento` (`Doc_TDocumento`, ignorando campo legado `Cancelado`), `SolicitudPuesto` (`Doc_RSolicitudPuesto`), `SolicitudFirma` (`Doc_RSolicitudFirma`), `Firma` (`Doc_TFirma`), `FirmaHistorial` (`Doc_TFirmaHistorial`), `FormatoArchivo` (`Doc_TFormatoArchivo`) y `ConfiguracionDocumento` (`Doc_TConfiguracionDocumento`).
    - Servicio `ISolicitudService` / `SolicitudService` con gestión completa de los 4 tipos de solicitud (*Nuevo Documento*, *Inactivación*, *Modificación*, *Remisión*), foliado anual (`SOL-AAAA-NNNN`), bloqueo de doble solicitud activa sobre el mismo documento, enfoque híbrido de firmas (auto-asignación de Rol `10` *Revisión Forma* y Rol `11` *Revisión Técnica* según `TipoDocumento.IdRevisionTecnica`, con ajuste opcional por el Administrador al aprobar), archivado en `Doc_TFirmaHistorial` en modificaciones, baja controlada en `IdEstatusDocumento = 7` respaldando `IdEstatusDocumentoAnterior`, remisión configurable mediante `AutoAprobarRemision`, rechazo con columna dedicada `MotivoRechazo` preservando `Observacion`, y notificaciones por correo vía `IEmailService` (MailKit).
    - Controlador REST `SolicitudesController` en `/api/documentos/solicitudes` protegido con `[Authorize]` y validación estricta de roles (`IdRol = 7` para Mis Solicitudes/Alta; `IdRol = 2` para Bandeja Admin/Aprobación/Rechazo/Configuración).
  - **Pruebas Unitarias (`xUnit`)**:
    - `SolicitudServiceTests` con 10 casos de prueba cubriendo alta híbrida con/sin revisión técnica, validaciones de firmas, aprobación con ajuste de firmantes, modificación con archivado de historial, inactivación a Baja, remisión manual y auto-aprobada, rechazo con motivo obligatorio preservando observación, bloqueo de doble solicitud activa y control estricto de roles/propiedad (**69/69** pruebas en verde).
  - **Frontend (`Next.js 16` & `Tailwind CSS v4`)**:
    - Rutas `/icalidad/documentos/solicitudes` (*Mis Solicitudes*), `/icalidad/documentos/solicitudes/create` (*Nueva Solicitud* con soporte `?tipo=1|2|3|4`) y `/icalidad/documentos/solicitudes/admin` (*Solicitudes por Atender - Admin*).
    - Capa de datos Server Actions (`frontend/lib/data/solicitudes.ts`) y tipos (`frontend/lib/schemas/solicitud.ts`) vía `apiFetch`.
    - Componentes modulares bajo `frontend/app/ui/documentos/solicitudes/`: filtros URL, badges de tipo/estatus compatibles con Dark Mode, modal de detalle con ajuste de firmantes y rechazo obligatorio, formulario dinámico por tipo de solicitud y switch de configuración `AutoAprobarRemision` en la bandeja del Administrador.
  - **Base de Datos y Documentación Normativa**:
    - Migración EF Core idempotente `20261209181340_Pd2SolicitudesSchemaAndMenu` (y scripts SQL equivalentes `docs/sql/pd-2-solicitudes.sql` y `docs/sql/pd-2-menu-solicitudes.sql`) para columnas `MotivoRechazo` y `AutoAprobarRemision`, reubicación de opciones bajo el árbol moderno de Poder Documental (`IdMenuPadre = 150`) e iconos `lucide-react`.
    - Mejora en `MenuService` (+ `MenuServiceTests`, **67/67** pruebas en verde) para incluir automáticamente nodos padre activos del árbol de menú cuando el usuario tiene acceso por rol a un submenú.
    - Matriz viva de cumplimiento normativo ISO 9001:2015 en `docs/cumplimiento-iso-9001.md` enlazada desde `README.md` y `docs/planes/poder-documental.md`.

## [1.9.0] - 2026-11-27

### Added
- **Módulo Poder Documental — Fase PD-1: Catálogo de Tipos de Documentos (`Doc_TTipoDocumento`)**:
  - **Backend (`.NET 9` & `EF Core`)**:
    - Entidad `TipoDocumento` (`Doc_TTipoDocumento`) y entidades base `Documento` (`Doc_TDocumento`) y `SolicitudDocumento` (`Doc_TSolicitud`) con configuraciones Fluent API usando `tb.UseSqlOutputClause(false)`.
    - Servicio `ITipoDocumentoService` / `TipoDocumentoService` con paginación normalizada (`pageNumber >= 1`, `pageSize` en `1..100`), cálculo de `TotalPages`, búsqueda, ordenamiento, unicidad de clave/nombre, validaciones de rango (`TiempoRevisionLimite >= 1`, `NumeroRevisionInicial >= 0`, `IdRevisionTecnica >= 1`), auditoría JWT y validación explícita de dependencias en `Doc_TDocumento` y `Doc_TSolicitud` al eliminar.
    - Controlador REST `TiposDocumentosController` en `/api/documentos/tipos` protegido con `[Authorize]`.
  - **Pruebas Unitarias (`xUnit`)**:
    - `TipoDocumentoServiceTests` con 18 casos de prueba cubriendo altas, actualizaciones, duplicados, espacios en blanco, validaciones de rango, paginación normalizada, `TotalPages`, listado activo, `GetById` y bloqueo de eliminación con documentos/solicitudes asociadas (**59/59** pruebas en verde).
  - **Frontend (`Next.js 16` & `Tailwind CSS v4`)**:
    - Rutas `/icalidad/documentos/tipos`, `/icalidad/documentos/tipos/create` y `/icalidad/documentos/tipos/[id]/edit`.
    - Esquema Zod (`tipo-documento.ts`) con `.trim()` y validación alineada al backend, Server Actions (`tipos-documentos.ts`) vía `apiFetch` sin acceso directo a `mssql`.
    - Formulario refactorizado bajo SOLID en 4 subcomponentes de sección (`datos-generales-section`, `reglas-codificacion-section`, `control-distribucion-section`, `clasificacion-section`) y botón *Cancelar* con `router.push('/icalidad/documentos/tipos')`.
  - **Base de Datos / Menú**:
    - Script SQL idempotente `docs/sql/pd-1-menu-tipos-documentos.sql` para habilitar la ruta `/icalidad/documentos/tipos` (`IdMenu = 11`) y el rol Administrador Poder Documental (`IdRol = 2`) en `IdMenu = 30`.

## [1.8.1] - 2026-11-23

### Added
- Variables `Smtp__*` (`SMTP_HOST`, `SMTP_PORT`, `SMTP_USER`, `SMTP_PASSWORD`, `SMTP_FROM`, `SMTP_ENABLE_SSL`) en `.github/workflows/deploy.yml` para el despliegue de producción en VPS.
- Documentación de la actualización de autenticación, Tailwind v4 y recuperación de contraseña en `GEMINI.md`.

## [1.8.0] - 2026-11-18

### Added
- **Rediseño UI/UX de Autenticación y Recuperación de Contraseña**:
  - **Frontend (`Next.js 16` & `Tailwind CSS v4`)**:
    - Nuevo componente de marca `BrandLogo` con isotipo SVG geométrico para `iCalidad`.
    - Layout reutilizable `AuthSplitLayout` con soporte completo de tema Claro/Oscuro (`ThemeSwitcher`).
    - Nuevo `LoginForm` con validación `react-hook-form` + `zod`, iconos en campos (`User`, `Lock`), alternancia de visibilidad de contraseña (`Eye`/`EyeOff`), estado de carga (`disabled={isPending}`) y alertas accesibles (`role="alert"`).
    - Opción **"Recordarme en este equipo"** conectada a la duración de la sesión (30 días si se marca; 8 horas por defecto).
    - Protección de rutas `/icalidad/:path*` mediante `frontend/middleware.ts` con retorno automático vía `callbackUrl` tras expirar o cerrar sesión.
    - Flujo completo de recuperación de contraseña en `/login/recuperar` y `/login/restablecer`.
  - **Backend (`.NET 9` & `EF Core`)**:
    - Endpoints `POST /api/auth/forgot-password` y `POST /api/auth/reset-password` con tokens HMAC-SHA256 de un solo uso (expiración de 15 min) y hash BCrypt.
    - Servicio `IEmailService` / `SmtpEmailService` implementado con **MailKit 5.0** (`STARTTLS` / `SSL`) configurado por variables de entorno `Smtp__*`, con respaldo de log en desarrollo.
    - Migración EF Core `20261119000253_ExpandEmpleadoPasswordLength` para ampliar `Gen_TEmpleado.Password` a `NVARCHAR(255)`.

### Changed
- **Centralización de Diseño en Tailwind CSS v4**:
  - Unificación de tokens semánticos en `frontend/app/globals.css` (`:root`, `:root.dark`, `@theme inline`, `@custom-variant dark` y `@utility bg-brand-grid`).
  - Normalización de componentes base (`card.tsx`, `input.tsx`, `button.tsx`, `label.tsx`) eliminando tokens huérfanos `*-theme-*` y añadiendo `Card variant="elevated"` e `Input` con `startIcon`/`endAdornment`.
  - Homologación de botones **Cancelar** en todos los catálogos (`gerencias`, `departamentos`, `puestos`, `empleados`, `normativas`, `procesos`, `requisitos`) para navegar al listado correspondiente en lugar de `router.back()`.

### Fixed
- Compatibilidad de cookies de sesión NextAuth en ambientes HTTP locales (`useSecureCookies` condicionado a `https://`) y `trustHost: true` en `auth.config.ts` para `middleware.ts`.

## [1.5.0] - 2026-09-28

### Added
- **Fase 5 - Módulo 4: Catálogo de Empleados, Puestos Asignados y Roles (`/icalidad/empleado`)**:
  - **Backend (.NET 9 WebAPI & EF Core)**:
    - Domain: Entidad `Empleado` enriquecida con auditoría completa y propiedades de navegación; nueva entidad de relación `EmpleadoPuesto` (`Gen_REmpleadoPuesto`); soporte para `IdEstatusRol` en `Rol`.
    - Infrastructure: Mapeos Fluent API en `EmpleadoConfiguration` con `tb.UseSqlOutputClause(false)`, `EmpleadoPuestoConfiguration` con clave compuesta e `IdEstatusRol` en `RolConfiguration`. Registro en `ApplicationDbContext`.
    - Application: DTOs en `EmpleadoDtos.cs`, contrato `IEmpleadoService` e implementación `EmpleadoService` con búsqueda integral, paginación, validación de unicidad de `UserName`, y sincronización diferencial transaccional automática de puestos y roles.
    - WebAPI: Controlador `EmpleadosController` (`GET /api/empleados`, `GET /api/empleados/list`, `GET /api/empleados/{id}`, `GET /api/empleados/{id}/puestos`, `GET /api/empleados/{id}/roles`, `POST /api/empleados`, `PUT /api/empleados/{id}`, `DELETE /api/empleados/{id}`) protegido con `[Authorize]` y extracción de claims JWT. Controlador `RolesController` (`GET /api/roles/list`).
  - **Pruebas Unitarias Automatizadas**:
    - `EmpleadoServiceTests` en `iCalidad.UnitTests` con 6 casos de prueba completos (creación, unicidad de usuario, sincronización diferencial de puestos/roles, consultas de sub-recursos y eliminación en cascada). 26/26 pruebas unitarias exitosas (100% passed).
  - **Frontend (Next.js 16)**:
    - Refactorización de `frontend/lib/data/empleados.ts` y `frontend/lib/data/roles.ts`, eliminando todas las conexiones directas a `mssql`, SPs (`PF_Gen_TEmpleado`, `PI_Gen_TEmpleado`, `PU_Gen_TEmpleado`, `PD_Gen_TEmpleado`, `PF_Gen_REmpleadoRol`) y consultas SQL cliente (`asignarPuestos`, `removerPuestos`, `asignarRoles`, `removerRoles`).
    - Delegación total de persistencia y lógica de asignaciones a través de `apiFetch` hacia la WebAPI.

## [1.4.0] - 2026-09-27

### Added
- **Fase 5 - Módulos 2 y 3: Catálogo de Departamentos y Puestos**:
  - Migración completa de Departamentos y Puestos a .NET 9 WebAPI y EF Core con consultas LINQ y pruebas unitarias integradas.
  - Implementación de `BearerSecuritySchemeTransformer` para habilitar autenticación Bearer JWT en la documentación interactiva Scalar OpenAPI (`/scalar/v1`).
- **Mejoras UX & Foco en Filtrado de Tablas**:
  - Corrección de pérdida de foco en cajas de texto de búsqueda de tablas al optimizar límites `<Suspense>` y transición no bloqueante en `DataTable`.

### Added
- **Fase 5 - Módulo 1: Catálogo de Gerencias (`/icalidad/gerencia`)**:
  - **Clean Architecture (.NET 9 WebAPI & EF Core)**:
    - Domain: Created `Gerencia` and `Departamento` entities with audit and null-safe properties.
    - Infrastructure: Implemented Fluent API mapping in `GerenciaConfiguration` and `DepartamentoConfiguration` to `Gen_TGerencia` and `Gen_TDepartamento`.
    - Application: Created `GerenciaDtos`, `IGerenciaService` interface, and `GerenciaService` implementing search filtering, dynamic ordering, pagination, uniqueness validation, and referential integrity verification (`BorrarGerencia: 'NoBorrar'`).
    - WebAPI: Developed `GerenciasController` (`GET /api/gerencias`, `GET /api/gerencias/list`, `GET /api/gerencias/{id}`, `POST /api/gerencias`, `PUT /api/gerencias/{id}`, `DELETE /api/gerencias/{id}`) protected by `[Authorize]` with safe audit extraction.
  - **Frontend SOLID Compliance & Decoupling**:
    - Refactored `frontend/lib/data/gerencias.ts` to fully eliminate direct database/Stored Procedure calls (`PF_Gen_TGerencia`, `PFK_Gen_TGerencia`, `PI_Gen_TGerencia`, `PU_Gen_TGerencia`, `PD_Gen_TGerencia`), delegating all operations to `apiFetch` against `/api/gerencias` with automatic JWT Bearer token propagation.
    - Verified Gerencias UI components (`page.tsx`, `gerencias-table.tsx`, `gerencia-table-wrapper.tsx`, `gerencia-actions.tsx`, `create-edit-form.tsx`) for strict adherence to SOLID design principles (SRP, OCP, LSP, ISP, DIP).
    - Added interactive tooltip on disabled delete action when a gerencia has linked departments (`BorrarGerencia: 'NoBorrar'`).

### Fixed & Security
- **Security Vulnerability Remediation**:
  - Upgraded Next.js to **`16.3.5`** alongside React 19 and configured transitive dependency overrides.
  - Resolved all 27 vulnerabilities reported by `pnpm audit` (audit result: **0 known vulnerabilities**).
- **Backend JSON Serialization & Error Handling**:
  - Configured ASP.NET Core JSON serializer to preserve **PascalCase** naming policy (`PropertyNamingPolicy = null`).
  - Added Global Exception Handling Middleware in WebAPI providing structured JSON diagnostics on unhandled exceptions.
  - Added `tb.UseSqlOutputClause(false)` in EF Core entity configurations to ensure full compatibility with SQL Server tables containing database triggers.
  - Added null safety across entity properties and LINQ queries to prevent `Data is Null` exceptions on legacy database records.

## [1.1.0] - 2026-09-10

### Added
- **Dynamic Menu Migration to .NET WebAPI & EF Core**:
  - Implemented `Menu` domain entity and Fluent API mapping (`Gen_TMenu`) in `iCalidad.Infrastructure`.
  - Created `MenuService` and `IMenuService` in `iCalidad.Application` to retrieve dynamic menu items filtered by the authenticated employee's roles.
  - Implemented `MenuController` (`GET /api/menu`) with JWT Bearer token claims-based authentication (`[Authorize]`).
  - Migrated frontend dynamic navigation (`frontend/lib/data/menu.ts` and `frontend/app/icalidad/layout.tsx`) to consume the REST API via `apiFetch`.
  - Added robust error handling and fallback support during navigation menu rendering.
- **Security & Authentication Module**:
  - Full JWT authentication flow with claims extraction and role authorization.
  - Integration of NextAuth with .NET backend `/api/auth/login`.
  - Centralized API client `apiFetch` with automatic JWT Bearer token propagation.
- **Docker & Infrastructure Pipeline**:
  - Dockerized full-stack deployment pipeline with Nginx reverse proxy routing `/api/` to backend and `/` to frontend.
  - Production containerization fixes eliminating host-dependent mount paths.

## [1.0.0] - 2026-09-10

### Added
- Restructured workspace into `/frontend` (Next.js) and `/backend` (C# .NET) directories.
- Initial C# / .NET 9 backend solution (`iCalidad.sln`) with Clean Architecture project structure: `Domain`, `Application`, `Infrastructure`, and `WebAPI`.
- Integration of Entity Framework Core in the `iCalidad.Infrastructure` project.
- Setup of a database query CLI utility (`scripts/db-query.js`).
- Setup and deployment of Microsoft SQL Server 2022 Developer edition container on the VPS via Docker Compose.
- Successful restoration of database backup (`28-ago-25-iCalidad.bak`).
