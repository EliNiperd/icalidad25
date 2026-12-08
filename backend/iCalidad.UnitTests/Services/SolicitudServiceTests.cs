using iCalidad.Application.Common.Interfaces;
using iCalidad.Application.DTOs;
using iCalidad.Application.Services;
using iCalidad.Domain.Entities;
using iCalidad.UnitTests.Common;

namespace iCalidad.UnitTests.Services
{
    public class SolicitudServiceTests
    {
        private sealed class FakeEmailService : IEmailService
        {
            public List<(string To, string Subject, string Body)> SentEmails { get; } = new();

            public Task SendEmailAsync(string toEmail, string subject, string htmlBody, CancellationToken cancellationToken = default)
            {
                SentEmails.Add((toEmail, subject, htmlBody));
                return Task.CompletedTask;
            }
        }

        private static async Task SeedBaseCatalogsAsync(iCalidad.Infrastructure.Persistence.ApplicationDbContext db)
        {
            db.Roles.AddRange(
                new Rol { IdRol = 2, NombreRol = "Poder Documental Administrador", IdEstatusRol = true },
                new Rol { IdRol = 7, NombreRol = "Poder Documental Usuario", IdEstatusRol = true },
                new Rol { IdRol = 10, NombreRol = "Revisión Forma", IdEstatusRol = true },
                new Rol { IdRol = 11, NombreRol = "Revisión Técnica", IdEstatusRol = true }
            );

            db.Empleados.AddRange(
                new Empleado { IdEmpleado = 1, NombreEmpleado = "Admin PD", UserName = "adminpd", Correo = "admin@test.com", IdEstatusEmpleado = true },
                new Empleado { IdEmpleado = 2, NombreEmpleado = "Usuario Solicitante", UserName = "usuario1", Correo = "solicitante@test.com", IdEstatusEmpleado = true },
                new Empleado { IdEmpleado = 3, NombreEmpleado = "Revisor Forma", UserName = "revforma", Correo = "forma@test.com", IdEstatusEmpleado = true },
                new Empleado { IdEmpleado = 4, NombreEmpleado = "Revisor Tecnico", UserName = "revtec", Correo = "tecnico@test.com", IdEstatusEmpleado = true },
                new Empleado { IdEmpleado = 5, NombreEmpleado = "Autorizador Final", UserName = "autoriza", Correo = "autoriza@test.com", IdEstatusEmpleado = true },
                new Empleado { IdEmpleado = 6, NombreEmpleado = "Elaborador Dos", UserName = "elabora2", Correo = "elabora2@test.com", IdEstatusEmpleado = true }
            );

            db.EmpleadosRoles.AddRange(
                new EmpleadoRol { IdEmpleado = 1, IdRol = 2 },
                new EmpleadoRol { IdEmpleado = 2, IdRol = 7 },
                new EmpleadoRol { IdEmpleado = 3, IdRol = 10 },
                new EmpleadoRol { IdEmpleado = 4, IdRol = 11 }
            );

            db.Normativas.Add(new Normativa { IdNormativa = 1, ClaveNormativa = "ISO9001", NombreNormativa = "ISO 9001:2015", IdEstatusNormativa = true });
            db.Departamentos.Add(new Departamento { IdDepartamento = 10, ClaveDepartamento = "CAL", NombreDepartamento = "Calidad", IdGerencia = 1, IdEstatusDepartamento = true });
            db.Puestos.AddRange(
                new Puesto { IdPuesto = 100, NombrePuesto = "Analista Calidad", IdDepartamento = 10, IdEstatusPuesto = true },
                new Puesto { IdPuesto = 101, NombrePuesto = "Supervisor Producción", IdDepartamento = 10, IdEstatusPuesto = true }
            );

            db.TiposDocumentos.AddRange(
                new TipoDocumento
                {
                    IdTipoDocumento = 1,
                    ClaveTipoDocumento = "PR",
                    NombreTipoDocumento = "Procedimiento",
                    IdEstatusTipoDocumento = true,
                    CodigoLibre = false,
                    CodigoDependiente = false,
                    NumeroRevisionInicial = 0,
                    IdRevisionTecnica = 1
                },
                new TipoDocumento
                {
                    IdTipoDocumento = 2,
                    ClaveTipoDocumento = "EXT",
                    NombreTipoDocumento = "Documento Externo",
                    IdEstatusTipoDocumento = true,
                    CodigoLibre = true,
                    CodigoDependiente = false,
                    NumeroRevisionInicial = 1,
                    IdRevisionTecnica = 0
                }
            );

            db.ConfiguracionesDocumentos.Add(new ConfiguracionDocumento
            {
                IdConfiguracionDocumento = 1,
                CalificacionAprobatoria = 80,
                VigenciaDocumento = 365,
                AutoAprobarRemision = false
            });

            await db.SaveChangesAsync();
        }

        [Fact]
        public async Task CreateAsync_NuevoDocumento_AutoAssignsFormaAndTecnicaAndNotifiesAdmin()
        {
            var db = TestDbContextFactory.CreateInMemoryContext(Guid.NewGuid().ToString());
            await SeedBaseCatalogsAsync(db);
            var email = new FakeEmailService();
            var service = new SolicitudService(db, email);

            var result = await service.CreateAsync(new CreateSolicitudRequest
            {
                IdTipoSolicitud = SolicitudConstantes.TipoNuevoDocumento,
                IdNormativa = 1,
                IdTipoDocumento = 1, // IdRevisionTecnica = 1
                IdDepartamento = 10,
                NombreDocumento = "Procedimiento de Control de Documentos",
                IdPuesto = 100,
                IdEmpleado = 2,
                IdFormatoArchivo = 1,
                Observacion = "Creación inicial del procedimiento.",
                ProcesosIds = new List<int> { 5, 8 },
                PuestosDistribucionIds = new List<int> { 100, 101 },
                Firmas = new List<SolicitudFirmaInputDto>
                {
                    new() { IdActividadFirma = SolicitudConstantes.ActividadElaboracion, IdEmpleado = 2 },
                    new() { IdActividadFirma = SolicitudConstantes.ActividadAutorizacion, IdEmpleado = 5 }
                }
            }, currentUserId: 2);

            Assert.Equal(1, result.Resultado);
            Assert.NotNull(result.IdSolicitud);

            var puestos = db.SolicitudesPuestos.Where(p => p.IdSolicitud == result.IdSolicitud).ToList();
            Assert.Equal(2, puestos.Count);

            var firmas = db.SolicitudesFirmas
                .Where(f => f.IdSolicitud == result.IdSolicitud)
                .OrderBy(f => f.Cuenta)
                .ToList();

            // Debe incluir Elaboración (2), Revisión Forma auto (3), Revisión Técnica auto (4), Autorización (5)
            Assert.Equal(4, firmas.Count);
            Assert.Equal(SolicitudConstantes.ActividadElaboracion, firmas[0].IdActividadFirma);
            Assert.Equal(2, firmas[0].IdEmpleado);
            Assert.Equal(SolicitudConstantes.ActividadRevisionForma, firmas[1].IdActividadFirma);
            Assert.Equal(3, firmas[1].IdEmpleado);
            Assert.Equal(SolicitudConstantes.ActividadRevisionTecnica, firmas[2].IdActividadFirma);
            Assert.Equal(4, firmas[2].IdEmpleado);
            Assert.Equal(SolicitudConstantes.ActividadAutorizacion, firmas[3].IdActividadFirma);
            Assert.Equal(5, firmas[3].IdEmpleado);

            Assert.Single(email.SentEmails);
            Assert.Equal("admin@test.com", email.SentEmails[0].To);
        }

        [Fact]
        public async Task CreateAsync_NuevoDocumento_WithoutRevisionTecnica_SkipsStage3()
        {
            var db = TestDbContextFactory.CreateInMemoryContext(Guid.NewGuid().ToString());
            await SeedBaseCatalogsAsync(db);
            var service = new SolicitudService(db);

            var result = await service.CreateAsync(new CreateSolicitudRequest
            {
                IdTipoSolicitud = SolicitudConstantes.TipoNuevoDocumento,
                IdNormativa = 1,
                IdTipoDocumento = 2, // CodigoLibre = true, IdRevisionTecnica = 0
                IdDepartamento = 10,
                NombreDocumento = "Norma Externa Cliente",
                IdPuesto = 100,
                IdEmpleado = 2,
                IdFormatoArchivo = 4,
                CodigoManual = "EXT-CLI-001",
                Firmas = new List<SolicitudFirmaInputDto>
                {
                    new() { IdActividadFirma = SolicitudConstantes.ActividadElaboracion, IdEmpleado = 2 },
                    new() { IdActividadFirma = SolicitudConstantes.ActividadAutorizacion, IdEmpleado = 5 }
                }
            }, currentUserId: 2);

            Assert.Equal(1, result.Resultado);
            var firmas = db.SolicitudesFirmas.Where(f => f.IdSolicitud == result.IdSolicitud).ToList();
            Assert.Equal(3, firmas.Count);
            Assert.DoesNotContain(firmas, f => f.IdActividadFirma == SolicitudConstantes.ActividadRevisionTecnica);
        }

        [Fact]
        public async Task CreateAsync_NuevoDocumento_MissingMandatorySignatures_ReturnsError()
        {
            var db = TestDbContextFactory.CreateInMemoryContext(Guid.NewGuid().ToString());
            await SeedBaseCatalogsAsync(db);
            var service = new SolicitudService(db);

            var result = await service.CreateAsync(new CreateSolicitudRequest
            {
                IdTipoSolicitud = SolicitudConstantes.TipoNuevoDocumento,
                IdNormativa = 1,
                IdTipoDocumento = 1,
                IdDepartamento = 10,
                NombreDocumento = "Documento Sin Autorizador",
                IdPuesto = 100,
                IdEmpleado = 2,
                IdFormatoArchivo = 1,
                Firmas = new List<SolicitudFirmaInputDto>
                {
                    new() { IdActividadFirma = SolicitudConstantes.ActividadElaboracion, IdEmpleado = 2 }
                }
            }, currentUserId: 2);

            Assert.Equal(-1, result.Resultado);
            Assert.Contains("Autorización", result.Mensaje);
        }

        [Fact]
        public async Task ApproveAsync_NuevoDocumento_CreatesDocumentAndMaterializesAdjustedSignatures()
        {
            var db = TestDbContextFactory.CreateInMemoryContext(Guid.NewGuid().ToString());
            await SeedBaseCatalogsAsync(db);
            var email = new FakeEmailService();
            var service = new SolicitudService(db, email);

            var createResult = await service.CreateAsync(new CreateSolicitudRequest
            {
                IdTipoSolicitud = SolicitudConstantes.TipoNuevoDocumento,
                IdNormativa = 1,
                IdTipoDocumento = 1,
                IdDepartamento = 10,
                NombreDocumento = "Instructivo de Calibración",
                IdPuesto = 100,
                IdEmpleado = 2,
                IdFormatoArchivo = 1,
                Firmas = new List<SolicitudFirmaInputDto>
                {
                    new() { IdActividadFirma = SolicitudConstantes.ActividadElaboracion, IdEmpleado = 2 },
                    new() { IdActividadFirma = SolicitudConstantes.ActividadAutorizacion, IdEmpleado = 5 }
                }
            }, currentUserId: 2);

            email.SentEmails.Clear();

            // El Admin ajusta el elaborador a Empleado 6 antes de aprobar
            var approveResult = await service.ApproveAsync(
                createResult.IdSolicitud!.Value,
                new ApproveSolicitudRequest
                {
                    FirmasAjustadas = new List<SolicitudFirmaInputDto>
                    {
                        new() { IdActividadFirma = SolicitudConstantes.ActividadElaboracion, IdEmpleado = 6 },
                        new() { IdActividadFirma = SolicitudConstantes.ActividadRevisionForma, IdEmpleado = 3 },
                        new() { IdActividadFirma = SolicitudConstantes.ActividadAutorizacion, IdEmpleado = 5 }
                    }
                },
                adminUserId: 1);

            Assert.Equal(1, approveResult.Resultado);
            Assert.NotNull(approveResult.IdDocumento);

            var doc = await db.Documentos.FindAsync(approveResult.IdDocumento!.Value);
            Assert.NotNull(doc);
            Assert.Equal(SolicitudConstantes.DocEstatusElaboracion, doc.IdEstatusDocumento);
            Assert.Equal(1, doc.NumeroDocumento);
            Assert.Equal(0, doc.RevisionDocumento);

            var firmas = db.Firmas.Where(f => f.IdDocumento == doc.IdDocumento).OrderBy(f => f.CuentaFirma).ToList();
            Assert.Equal(3, firmas.Count);
            Assert.Equal(6, firmas[0].IdEmpleado);
            Assert.Equal(1, firmas[0].Aceptado); // Primer elaborador activado
            Assert.Equal(0, firmas[1].Aceptado);
            Assert.Equal(0, firmas[2].Aceptado);

            // Correo al solicitante (2) y al nuevo elaborador (6)
            Assert.Equal(2, email.SentEmails.Count);
            Assert.Contains(email.SentEmails, e => e.To == "solicitante@test.com");
            Assert.Contains(email.SentEmails, e => e.To == "elabora2@test.com");
        }

        [Fact]
        public async Task CreateAsync_Modificacion_BlocksDuplicateActiveRequestOnSameDocument()
        {
            var db = TestDbContextFactory.CreateInMemoryContext(Guid.NewGuid().ToString());
            await SeedBaseCatalogsAsync(db);

            db.Documentos.Add(new Documento
            {
                IdDocumento = 50,
                NombreDocumento = "Procedimiento Existente",
                IdEstatusDocumento = SolicitudConstantes.DocEstatusImplementado,
                RevisionDocumento = 2,
                IdTipoDocumento = 1,
                IdDepartamento = 10
            });
            await db.SaveChangesAsync();

            var service = new SolicitudService(db);

            var first = await service.CreateAsync(new CreateSolicitudRequest
            {
                IdTipoSolicitud = SolicitudConstantes.TipoModificacion,
                IdDocumento = 50,
                Observacion = "Actualizar sección 4.2"
            }, currentUserId: 2);

            var second = await service.CreateAsync(new CreateSolicitudRequest
            {
                IdTipoSolicitud = SolicitudConstantes.TipoInactivacion,
                IdDocumento = 50,
                Observacion = "Intento simultáneo"
            }, currentUserId: 2);

            Assert.Equal(1, first.Resultado);
            Assert.Equal(-1, second.Resultado);
            Assert.Contains("activa", second.Mensaje, StringComparison.OrdinalIgnoreCase);
        }

        [Fact]
        public async Task ApproveAsync_Modificacion_ArchivesFirmasAndMovesDocToRevision()
        {
            var db = TestDbContextFactory.CreateInMemoryContext(Guid.NewGuid().ToString());
            await SeedBaseCatalogsAsync(db);

            db.Documentos.Add(new Documento
            {
                IdDocumento = 60,
                NombreDocumento = "Manual Operativo",
                IdEstatusDocumento = SolicitudConstantes.DocEstatusImplementado,
                RevisionDocumento = 3,
                IdTipoDocumento = 1,
                IdDepartamento = 10,
                IdEmpleado = 2
            });
            db.Firmas.AddRange(
                new Firma { IdDocumento = 60, IdEmpleado = 2, IdActividadFirma = 1, CuentaFirma = 1, Aceptado = 1, FirmaCodigo = "2", FechaFirma = DateTime.UtcNow.AddDays(-10) },
                new Firma { IdDocumento = 60, IdEmpleado = 5, IdActividadFirma = 5, CuentaFirma = 2, Aceptado = 1, FirmaCodigo = "5", FechaFirma = DateTime.UtcNow.AddDays(-9) }
            );
            await db.SaveChangesAsync();

            var email = new FakeEmailService();
            var service = new SolicitudService(db, email);

            var create = await service.CreateAsync(new CreateSolicitudRequest
            {
                IdTipoSolicitud = SolicitudConstantes.TipoModificacion,
                IdDocumento = 60,
                Observacion = "Ajustes por auditoría interna"
            }, currentUserId: 2);

            var approve = await service.ApproveAsync(create.IdSolicitud!.Value, null, adminUserId: 1);

            Assert.Equal(1, approve.Resultado);

            var doc = await db.Documentos.FindAsync(60);
            Assert.Equal(SolicitudConstantes.DocEstatusRevision, doc!.IdEstatusDocumento);
            Assert.Equal(SolicitudConstantes.DocEstatusImplementado, doc.IdEstatusDocumentoAnterior);

            var historial = db.FirmasHistorial.Where(h => h.IdDocumento == 60 && h.RevisionDocumento == 3).ToList();
            Assert.Equal(2, historial.Count);

            var firmasReset = db.Firmas.Where(f => f.IdDocumento == 60).OrderBy(f => f.CuentaFirma).ToList();
            Assert.Equal(1, firmasReset[0].Aceptado);
            Assert.Null(firmasReset[0].FechaFirma);
            Assert.Equal(0, firmasReset[1].Aceptado);
            Assert.Null(firmasReset[1].FirmaCodigo);
        }

        [Fact]
        public async Task ApproveAsync_Inactivacion_MovesDocumentToBajaAndBacksUpPreviousStatus()
        {
            var db = TestDbContextFactory.CreateInMemoryContext(Guid.NewGuid().ToString());
            await SeedBaseCatalogsAsync(db);

            db.Documentos.Add(new Documento
            {
                IdDocumento = 70,
                NombreDocumento = "Formato Obsoleto",
                IdEstatusDocumento = SolicitudConstantes.DocEstatusDistribuido,
                RevisionDocumento = 1
            });
            await db.SaveChangesAsync();

            var service = new SolicitudService(db);
            var create = await service.CreateAsync(new CreateSolicitudRequest
            {
                IdTipoSolicitud = SolicitudConstantes.TipoInactivacion,
                IdDocumento = 70,
                Observacion = "Reemplazado por nuevo sistema digital"
            }, currentUserId: 2);

            var approve = await service.ApproveAsync(create.IdSolicitud!.Value, null, adminUserId: 1);

            Assert.Equal(1, approve.Resultado);
            var doc = await db.Documentos.FindAsync(70);
            Assert.Equal(SolicitudConstantes.DocEstatusBaja, doc!.IdEstatusDocumento);
            Assert.Equal(SolicitudConstantes.DocEstatusDistribuido, doc.IdEstatusDocumentoAnterior);
        }

        [Fact]
        public async Task CreateAsync_Remision_RespectsAutoAprobarRemisionConfiguration()
        {
            var db = TestDbContextFactory.CreateInMemoryContext(Guid.NewGuid().ToString());
            await SeedBaseCatalogsAsync(db);

            db.Documentos.AddRange(
                new Documento { IdDocumento = 80, NombreDocumento = "Doc Remision Manual", IdEstatusDocumento = SolicitudConstantes.DocEstatusImplementado, RevisionDocumento = 1 },
                new Documento { IdDocumento = 81, NombreDocumento = "Doc Remision Auto", IdEstatusDocumento = SolicitudConstantes.DocEstatusImplementado, RevisionDocumento = 1 }
            );
            await db.SaveChangesAsync();

            var service = new SolicitudService(db);

            // 1. Modo Manual (default AutoAprobarRemision = false)
            var manualRes = await service.CreateAsync(new CreateSolicitudRequest
            {
                IdTipoSolicitud = SolicitudConstantes.TipoRemision,
                IdDocumento = 80,
                Observacion = "Revisión anual sin cambios"
            }, currentUserId: 2);

            var solManual = await db.SolicitudesDocumentos.FindAsync(manualRes.IdSolicitud!.Value);
            var docManual = await db.Documentos.FindAsync(80);
            Assert.Equal(SolicitudConstantes.EstatusProceso, solManual!.IdEstatusSolicitud);
            Assert.Null(docManual!.FechaReemision);

            // Admin aprueba la remisión manual
            var approveManual = await service.ApproveAsync(solManual.IdSolicitud, null, adminUserId: 1);
            Assert.Equal(1, approveManual.Resultado);
            Assert.NotNull((await db.Documentos.FindAsync(80))!.FechaReemision);

            // 2. Activar AutoAprobarRemision = true
            var updatedCfg = await service.UpdateConfiguracionAsync(new UpdateConfiguracionDocumentoRequest { AutoAprobarRemision = true });
            Assert.True(updatedCfg.AutoAprobarRemision);

            var autoRes = await service.CreateAsync(new CreateSolicitudRequest
            {
                IdTipoSolicitud = SolicitudConstantes.TipoRemision,
                IdDocumento = 81,
                Observacion = "Revisión periódica vigente"
            }, currentUserId: 2);

            var solAuto = await db.SolicitudesDocumentos.FindAsync(autoRes.IdSolicitud!.Value);
            var docAuto = await db.Documentos.FindAsync(81);
            Assert.Equal(SolicitudConstantes.EstatusAceptada, solAuto!.IdEstatusSolicitud);
            Assert.NotNull(docAuto!.FechaReemision);
            Assert.Equal(1, docAuto.FechaReemision!.Value.Day);
        }

        [Fact]
        public async Task RejectAsync_RequiresMotivoAndPreservesOriginalObservacion()
        {
            var db = TestDbContextFactory.CreateInMemoryContext(Guid.NewGuid().ToString());
            await SeedBaseCatalogsAsync(db);

            db.Documentos.Add(new Documento
            {
                IdDocumento = 90,
                NombreDocumento = "Doc Para Rechazar",
                IdEstatusDocumento = SolicitudConstantes.DocEstatusImplementado,
                RevisionDocumento = 0
            });
            await db.SaveChangesAsync();

            var email = new FakeEmailService();
            var service = new SolicitudService(db, email);

            var create = await service.CreateAsync(new CreateSolicitudRequest
            {
                IdTipoSolicitud = SolicitudConstantes.TipoModificacion,
                IdDocumento = 90,
                Observacion = "Justificación original del usuario"
            }, currentUserId: 2);

            email.SentEmails.Clear();

            // Rechazo sin motivo -> error
            var emptyReject = await service.RejectAsync(create.IdSolicitud!.Value, new RejectSolicitudRequest { MotivoRechazo = "   " }, adminUserId: 1);
            Assert.Equal(-1, emptyReject.Resultado);

            // Rechazo válido
            var validReject = await service.RejectAsync(create.IdSolicitud!.Value, new RejectSolicitudRequest { MotivoRechazo = "Falta anexar evidencia de cambio" }, adminUserId: 1);
            Assert.Equal(1, validReject.Resultado);

            var saved = await db.SolicitudesDocumentos.FindAsync(create.IdSolicitud!.Value);
            Assert.Equal(SolicitudConstantes.EstatusRechazada, saved!.IdEstatusSolicitud);
            Assert.Equal("Justificación original del usuario", saved.Observacion);
            Assert.Equal("Falta anexar evidencia de cambio", saved.MotivoRechazo);

            Assert.Single(email.SentEmails);
            Assert.Equal("solicitante@test.com", email.SentEmails[0].To);
            Assert.Contains("Falta anexar evidencia de cambio", email.SentEmails[0].Body);
        }

        [Fact]
        public async Task HasRoleAsync_And_GetByIdAsync_EnforceStrictRolesAndOwnership()
        {
            var db = TestDbContextFactory.CreateInMemoryContext(Guid.NewGuid().ToString());
            await SeedBaseCatalogsAsync(db);

            db.SolicitudesDocumentos.Add(new SolicitudDocumento
            {
                IdSolicitud = 500,
                NumeroSolicitud = 1,
                IdTipoSolicitud = SolicitudConstantes.TipoNuevoDocumento,
                IdEmpleadoSolicitante = 2,
                NombreDocumento = "Doc Privado",
                IdEstatusSolicitud = SolicitudConstantes.EstatusProceso,
                FechaAlta = DateTime.UtcNow
            });
            await db.SaveChangesAsync();

            var service = new SolicitudService(db);

            Assert.True(await service.HasRoleAsync(1, SolicitudConstantes.RolPoderDocumentalAdmin));
            Assert.False(await service.HasRoleAsync(1, SolicitudConstantes.RolPoderDocumentalUsuario));
            Assert.True(await service.HasRoleAsync(2, SolicitudConstantes.RolPoderDocumentalUsuario));
            Assert.False(await service.HasRoleAsync(2, SolicitudConstantes.RolPoderDocumentalAdmin));

            // Propietario puede ver su solicitud
            Assert.NotNull(await service.GetByIdAsync(500, currentUserId: 2, isAdmin: false));
            // Otro usuario no propietario no puede verla
            Assert.Null(await service.GetByIdAsync(500, currentUserId: 6, isAdmin: false));
            // Admin sí puede verla
            Assert.NotNull(await service.GetByIdAsync(500, currentUserId: 1, isAdmin: true));
        }
    }
}
