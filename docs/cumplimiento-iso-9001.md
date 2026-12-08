# Matriz de Cumplimiento Normativo — ISO 9001:2015 (Suite iCalidad)

> **Propósito:** Registrar de manera trazable cómo cada módulo, flujo y decisión técnica de **iCalidad** da cumplimiento a los requisitos de **ISO 9001:2015** (y referencias complementarias como ISO/IEC 27001 y 21 CFR Part 11).  
> Este documento se actualiza de forma incremental al cierre de cada fase de desarrollo.

---

## 1. Módulo Core (`iCalidad`)

| Proceso / Funcionalidad | Cláusula ISO 9001:2015 | Mecanismo de Cumplimiento en la Aplicación | Evidencia / Tabla / Artefacto |
| :--- | :--- | :--- | :--- |
| **Estructura Organizacional** (Gerencias, Departamentos, Puestos, Empleados) | **5.3** Roles, responsabilidades y autoridades | Asignación explícita de puestos y departamentos responsables a cada documento y proceso, con trazabilidad de altas y modificaciones. | `Gen_TGerencia`, `Gen_TDepartamento`, `Gen_TPuesto`, `Gen_TEmpleado`, `Gen_REmpleadoPuesto` |
| **Seguridad, Autenticación y Roles** | **7.5.3.2** Control de acceso a la información documentada | Autenticación JWT con separación estricta de privilegios por `IdRol` (ej. Rol `2` Administrador PD vs Rol `7` Usuario PD) y registro de auditoría (`IdEmpleadoAlta`, `IdEmpleadoActualiza`). | `Gen_TRol`, `Gen_REmpleadoRol`, `AuthenticationService`, `SolicitudesController` |
| **Mapa de Procesos y Normativas** | **4.4** Sistema de gestión de la calidad y sus procesos | Catálogos de Normativas, Requisitos, Procesos y Subprocesos vinculados directamente a cada documento controlado. | `Gen_TNormativa`, `Gen_TRequisito`, `Gen_TProceso`, `Gen_TSubProceso` |

---

## 2. Módulo Poder Documental (`Doc_*`)

### PD-1: Catálogo de Tipos de Documentos
| Proceso / Funcionalidad | Cláusula ISO 9001:2015 | Mecanismo de Cumplimiento en la Aplicación | Evidencia / Tabla / Artefacto |
| :--- | :--- | :--- | :--- |
| **Identificación y Formato de Documentos** | **7.5.2 a)** Identificación y descripción (título, fecha, autor, número de referencia) | Reglas centralizadas por Tipo de Documento: clave única, codificación automática/dependiente/libre (`CodigoLibre`, `CodigoDependiente`, `CodigoPadre`) y número de revisión inicial (`NumeroRevisionInicial`). | `Doc_TTipoDocumento`, `TipoDocumentoService` |
| **Control de Distribución y Uso** | **7.5.3.1 / 7.5.3.2** Disponibilidad, idoneidad y protección contra uso inadecuado | Banderas `Imprimir`, `GuardarComo`, `Registro`, `DocumentoExterno` y periodo de vigencia/revisión (`TiempoRevisionLimite`). | `Doc_TTipoDocumento` |
| **Integridad Referencial** | **7.5.3.2** Preservación y retención | Bloqueo explícito de eliminación de un Tipo de Documento si existen documentos o solicitudes asociados. | `TipoDocumentoService.DeleteAsync` |

### PD-2: Solicitudes de Documentos y Bandeja del Administrador
| Proceso / Funcionalidad | Cláusula ISO 9001:2015 | Mecanismo de Cumplimiento en la Aplicación | Evidencia / Tabla / Artefacto |
| :--- | :--- | :--- | :--- |
| **Solicitud Formal de Cambios** (Alta, Modificación, Inactivación, Remisión) | **7.5.2 / 7.5.3.2 c)** Control de cambios | Toda creación, modificación, baja o confirmación de vigencia inicia mediante una solicitud foliada (`SOL-AAAA-NNNN`) con justificación documentada (`Observacion`), bloqueando solicitudes simultáneas activas sobre un mismo documento. | `Doc_TSolicitud`, `SolicitudService.CreateAsync` |
| **Validación de Ruta de Revisión y Aprobación (Enfoque Híbrido)** | **7.5.2 c)** Revisión y aprobación con respecto a la conveniencia y adecuación | El solicitante define Elaboración, Revisión y Autorización; el sistema pre-asigna automáticamente Revisión Forma (Rol `10`) y Revisión Técnica (Rol `11`, cuando `TipoDocumento.IdRevisionTecnica` lo requiere). El Administrador (Rol `2`) valida y puede ajustar la ruta antes de aprobar y materializar `Doc_TFirma`. | `Doc_RSolicitudFirma`, `Doc_TFirma`, `SolicitudService.ApproveAsync` |
| **Trazabilidad de Rechazos** | **7.5.3.2** Control y registro de decisiones | El rechazo exige un motivo obligatorio almacenado en `MotivoRechazo` preservando intacta la `Observacion` original del solicitante, con fecha, autorizador y notificación por correo. | `Doc_TSolicitud.MotivoRechazo`, `SolicitudService.RejectAsync` |
| **Prevención del Uso No Intencionado de Obsoletos** | **7.5.3.2 d)** Retención y disposición | Al aprobar una solicitud de Inactivación, el documento transiciona a estatus `Baja (7)` respaldando `IdEstatusDocumentoAnterior` para auditoría, excluyéndolo de consultas de documentos vigentes. | `Doc_TDocumento`, `SolicitudService.ApproveInactivacionAsync` |
| **Preservación de Historial de Firmas en Modificaciones** | **7.5.3.2 c)** Control de versiones y trazabilidad histórica | Antes de reiniciar el ciclo de firmas de un documento en `Revisión (5)`, el sistema archiva las firmas de la revisión vigente en `Doc_TFirmaHistorial`. | `Doc_TFirmaHistorial`, `SolicitudService.ApproveModificacionAsync` |
| **Remisión / Revisión Periódica Configurable** | **7.5.2 / 7.5.3** Vigencia de la información documentada | Permite confirmar vigencia sin cambios actualizando `FechaReemision`, configurable por el Administrador (`AutoAprobarRemision`) entre aprobación automática o intervención obligatoria del Administrador. | `Doc_TConfiguracionDocumento.AutoAprobarRemision` |

---

## 3. Fases Planificadas (Resumen de Controles Previstos)

- **PD-3 (Binarios y PDF Asistido):** Inmutabilidad de revisiones en almacenamiento controlado, hash criptográfico SHA-256 por versión y conversión asistida a PDF (`7.5.3.1`, `7.5.3.2`).
- **PD-4 (Flujo de Firmas ISO):** Re-autenticación por contraseña en cada firma para no repudio (`7.5.2 c`, ISO/IEC 27001, 21 CFR Part 11) e incremento automático de revisión (`0 → 1 → 2...`).
- **PD-5 (Carpetas Virtuales y Consulta):** Aislamiento por puesto (`Gen_REmpleadoPuesto`), visor controlado con marca de agua (*Copia Controlada*) y segregación de obsoletos (`7.5.3.2`).
- **PD-6 (Capacitación / Evaluaciones):** Evidencia de toma de conciencia y competencia previa a transición a `Implementado (4)` (`7.2`, `7.3`).
- **PD-7 (Lista Maestra y Reportes):** Control de lista maestra vigente, alertas de vencimiento (`TiempoRevisionLimite`) e historial completo de cambios (`7.5.3`).
