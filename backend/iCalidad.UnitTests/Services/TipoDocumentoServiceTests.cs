using iCalidad.Application.DTOs;
using iCalidad.Application.Services;
using iCalidad.Domain.Entities;
using iCalidad.UnitTests.Common;

namespace iCalidad.UnitTests.Services
{
    public class TipoDocumentoServiceTests
    {
        [Fact]
        public async Task CreateAsync_ValidRequest_CreatesWithAuditAndDefaults()
        {
            // Arrange
            var db = TestDbContextFactory.CreateInMemoryContext(Guid.NewGuid().ToString());
            var service = new TipoDocumentoService(db);
            var request = new CreateTipoDocumentoRequest
            {
                ClaveTipoDocumento = "PR",
                NombreTipoDocumento = "Procedimientos",
                CodigoPadre = true,
                TiempoRevisionLimite = 365,
                Proceso = true
            };

            // Act
            var result = await service.CreateAsync(request, currentUserId: 42);

            // Assert
            Assert.Equal(1, result.Resultado);
            Assert.NotNull(result.IdTipoDocumento);
            var saved = await db.TiposDocumentos.FindAsync(result.IdTipoDocumento);
            Assert.NotNull(saved);
            Assert.Equal("PR", saved.ClaveTipoDocumento);
            Assert.Equal("Procedimientos", saved.NombreTipoDocumento);
            Assert.Equal(365, saved.TiempoRevisionLimite);
            Assert.True(saved.CodigoPadre);
            Assert.Equal(42, saved.IdEmpleadoAlta);
            Assert.NotNull(saved.FechaAlta);
        }

        [Fact]
        public async Task CreateAsync_DuplicateClaveOrNombre_ReturnsError()
        {
            // Arrange
            var db = TestDbContextFactory.CreateInMemoryContext(Guid.NewGuid().ToString());
            db.TiposDocumentos.Add(new TipoDocumento
            {
                IdTipoDocumento = 1,
                ClaveTipoDocumento = "PR",
                NombreTipoDocumento = "Procedimientos",
                IdEstatusTipoDocumento = true
            });
            await db.SaveChangesAsync();

            var service = new TipoDocumentoService(db);

            // Act - Clave duplicada
            var resultClave = await service.CreateAsync(new CreateTipoDocumentoRequest
            {
                ClaveTipoDocumento = "pr",
                NombreTipoDocumento = "Otro Tipo"
            }, currentUserId: 10);

            // Act - Nombre duplicado
            var resultNombre = await service.CreateAsync(new CreateTipoDocumentoRequest
            {
                ClaveTipoDocumento = "OT",
                NombreTipoDocumento = "procedimientos"
            }, currentUserId: 10);

            // Assert
            Assert.Equal(-1, resultClave.Resultado);
            Assert.Contains("clave", resultClave.Mensaje, StringComparison.OrdinalIgnoreCase);

            Assert.Equal(-1, resultNombre.Resultado);
            Assert.Contains("nombre", resultNombre.Mensaje, StringComparison.OrdinalIgnoreCase);
        }

        [Fact]
        public async Task UpdateAsync_ValidRequest_UpdatesFlagsAndAudit()
        {
            // Arrange
            var db = TestDbContextFactory.CreateInMemoryContext(Guid.NewGuid().ToString());
            db.TiposDocumentos.Add(new TipoDocumento
            {
                IdTipoDocumento = 1,
                ClaveTipoDocumento = "IN",
                NombreTipoDocumento = "Instructivos",
                IdEstatusTipoDocumento = true,
                Imprimir = false,
                GuardarComo = false,
                TiempoRevisionLimite = 365
            });
            await db.SaveChangesAsync();

            var service = new TipoDocumentoService(db);
            var updateRequest = new UpdateTipoDocumentoRequest
            {
                ClaveTipoDocumento = "IN-OP",
                NombreTipoDocumento = "Instructivos de Operación",
                IdEstatusTipoDocumento = false,
                Imprimir = true,
                GuardarComo = true,
                Registro = true,
                DocumentoExterno = false,
                DocumentoEsp = true,
                CodigoLibre = true,
                TiempoRevisionLimite = 730,
                NumeroRevisionInicial = 1,
                Proceso = false
            };

            // Act
            var result = await service.UpdateAsync(1, updateRequest, currentUserId: 99);

            // Assert
            Assert.Equal(1, result.Resultado);
            var updated = await db.TiposDocumentos.FindAsync(1);
            Assert.NotNull(updated);
            Assert.Equal("IN-OP", updated.ClaveTipoDocumento);
            Assert.Equal("Instructivos de Operación", updated.NombreTipoDocumento);
            Assert.False(updated.IdEstatusTipoDocumento);
            Assert.True(updated.Imprimir);
            Assert.True(updated.GuardarComo);
            Assert.True(updated.Registro);
            Assert.True(updated.DocumentoEsp);
            Assert.True(updated.CodigoLibre);
            Assert.Equal(730, updated.TiempoRevisionLimite);
            Assert.Equal(1, updated.NumeroRevisionInicial);
            Assert.False(updated.Proceso);
            Assert.Equal(99, updated.IdEmpleadoActualiza);
            Assert.NotNull(updated.FechaActualiza);
        }

        [Fact]
        public async Task DeleteAsync_NotFound_ReturnsError()
        {
            // Arrange
            var db = TestDbContextFactory.CreateInMemoryContext(Guid.NewGuid().ToString());
            var service = new TipoDocumentoService(db);

            // Act
            var result = await service.DeleteAsync(999);

            // Assert
            Assert.Equal(-1, result.Resultado);
        }

        [Fact]
        public async Task DeleteAsync_Existing_DeletesSuccessfully()
        {
            // Arrange
            var db = TestDbContextFactory.CreateInMemoryContext(Guid.NewGuid().ToString());
            db.TiposDocumentos.Add(new TipoDocumento
            {
                IdTipoDocumento = 1,
                ClaveTipoDocumento = "RC",
                NombreTipoDocumento = "Registros",
                IdEstatusTipoDocumento = true
            });
            await db.SaveChangesAsync();

            var service = new TipoDocumentoService(db);

            // Act
            var result = await service.DeleteAsync(1);

            // Assert
            Assert.Equal(1, result.Resultado);
            var deleted = await db.TiposDocumentos.FindAsync(1);
            Assert.Null(deleted);
        }

        [Fact]
        public async Task GetPagedAsync_SearchAndPagination_ReturnsFilteredResults()
        {
            // Arrange
            var db = TestDbContextFactory.CreateInMemoryContext(Guid.NewGuid().ToString());
            db.TiposDocumentos.AddRange(
                new TipoDocumento { IdTipoDocumento = 1, ClaveTipoDocumento = "PR", NombreTipoDocumento = "Procedimientos", IdEstatusTipoDocumento = true },
                new TipoDocumento { IdTipoDocumento = 2, ClaveTipoDocumento = "IN", NombreTipoDocumento = "Instructivos", IdEstatusTipoDocumento = true },
                new TipoDocumento { IdTipoDocumento = 3, ClaveTipoDocumento = "MN", NombreTipoDocumento = "Manuales", IdEstatusTipoDocumento = false }
            );
            await db.SaveChangesAsync();

            var service = new TipoDocumentoService(db);

            // Act
            var result = await service.GetPagedAsync("PR", 1, 10, "NombreTipoDocumento", "ASC");

            // Assert
            Assert.Equal(1, result.TotalRecords);
            Assert.Single(result.Items);
            Assert.Equal("PR", result.Items.First().ClaveTipoDocumento);
        }

        [Fact]
        public async Task CreateAsync_InvalidTiempoRevisionLimite_ReturnsError()
        {
            // Arrange
            var db = TestDbContextFactory.CreateInMemoryContext(Guid.NewGuid().ToString());
            var service = new TipoDocumentoService(db);

            // Act
            var result = await service.CreateAsync(new CreateTipoDocumentoRequest
            {
                ClaveTipoDocumento = "PR",
                NombreTipoDocumento = "Procedimientos",
                TiempoRevisionLimite = 0
            }, currentUserId: 10);

            // Assert
            Assert.Equal(-1, result.Resultado);
            Assert.Contains("al menos 1 día", result.Mensaje);
        }

        [Fact]
        public async Task GetPagedAsync_InvalidPageParams_NormalizesValues()
        {
            // Arrange
            var db = TestDbContextFactory.CreateInMemoryContext(Guid.NewGuid().ToString());
            db.TiposDocumentos.Add(new TipoDocumento
            {
                IdTipoDocumento = 1,
                ClaveTipoDocumento = "PR",
                NombreTipoDocumento = "Procedimientos",
                IdEstatusTipoDocumento = true
            });
            await db.SaveChangesAsync();

            var service = new TipoDocumentoService(db);

            // Act
            var result = await service.GetPagedAsync(null, pageNumber: -2, pageSize: 500, null, null);

            // Assert
            Assert.Equal(1, result.PageNumber);
            Assert.Equal(100, result.PageSize);
            Assert.Single(result.Items);
        }

        [Fact]
        public async Task DeleteAsync_WithAssociatedDocumentos_ReturnsError()
        {
            // Arrange
            var db = TestDbContextFactory.CreateInMemoryContext(Guid.NewGuid().ToString());
            db.TiposDocumentos.Add(new TipoDocumento
            {
                IdTipoDocumento = 1,
                ClaveTipoDocumento = "PR",
                NombreTipoDocumento = "Procedimientos",
                IdEstatusTipoDocumento = true
            });
            db.Documentos.Add(new Documento
            {
                IdDocumento = 100,
                IdTipoDocumento = 1
            });
            await db.SaveChangesAsync();

            var service = new TipoDocumentoService(db);

            // Act
            var result = await service.DeleteAsync(1);

            // Assert
            Assert.Equal(-1, result.Resultado);
            Assert.Contains("documentos asociados", result.Mensaje, StringComparison.OrdinalIgnoreCase);
            Assert.NotNull(await db.TiposDocumentos.FindAsync(1));
        }

        [Fact]
        public async Task DeleteAsync_WithAssociatedSolicitudes_ReturnsError()
        {
            // Arrange
            var db = TestDbContextFactory.CreateInMemoryContext(Guid.NewGuid().ToString());
            db.TiposDocumentos.Add(new TipoDocumento
            {
                IdTipoDocumento = 1,
                ClaveTipoDocumento = "PR",
                NombreTipoDocumento = "Procedimientos",
                IdEstatusTipoDocumento = true
            });
            db.SolicitudesDocumentos.Add(new SolicitudDocumento
            {
                IdSolicitud = 200,
                IdTipoDocumento = 1
            });
            await db.SaveChangesAsync();

            var service = new TipoDocumentoService(db);

            // Act
            var result = await service.DeleteAsync(1);

            // Assert
            Assert.Equal(-1, result.Resultado);
            Assert.Contains("solicitudes asociadas", result.Mensaje, StringComparison.OrdinalIgnoreCase);
            Assert.NotNull(await db.TiposDocumentos.FindAsync(1));
        }

        [Fact]
        public async Task UpdateAsync_InvalidTiempoRevisionLimite_ReturnsError()
        {
            // Arrange
            var db = TestDbContextFactory.CreateInMemoryContext(Guid.NewGuid().ToString());
            db.TiposDocumentos.Add(new TipoDocumento
            {
                IdTipoDocumento = 1,
                ClaveTipoDocumento = "PR",
                NombreTipoDocumento = "Procedimientos",
                TiempoRevisionLimite = 365,
                IdEstatusTipoDocumento = true
            });
            await db.SaveChangesAsync();

            var service = new TipoDocumentoService(db);

            // Act
            var result = await service.UpdateAsync(1, new UpdateTipoDocumentoRequest
            {
                ClaveTipoDocumento = "PR",
                NombreTipoDocumento = "Procedimientos",
                TiempoRevisionLimite = 0
            }, currentUserId: 10);

            // Assert
            Assert.Equal(-1, result.Resultado);
            Assert.Contains("al menos 1 día", result.Mensaje);
            var existing = await db.TiposDocumentos.FindAsync(1);
            Assert.Equal(365, existing!.TiempoRevisionLimite);
        }

        [Fact]
        public async Task UpdateAsync_DuplicateClaveOrNombre_ReturnsError()
        {
            // Arrange
            var db = TestDbContextFactory.CreateInMemoryContext(Guid.NewGuid().ToString());
            db.TiposDocumentos.AddRange(
                new TipoDocumento { IdTipoDocumento = 1, ClaveTipoDocumento = "PR", NombreTipoDocumento = "Procedimientos", IdEstatusTipoDocumento = true },
                new TipoDocumento { IdTipoDocumento = 2, ClaveTipoDocumento = "IN", NombreTipoDocumento = "Instructivos", IdEstatusTipoDocumento = true }
            );
            await db.SaveChangesAsync();

            var service = new TipoDocumentoService(db);

            // Act
            var dupClave = await service.UpdateAsync(2, new UpdateTipoDocumentoRequest
            {
                ClaveTipoDocumento = "pr",
                NombreTipoDocumento = "Instructivos",
                TiempoRevisionLimite = 365
            }, currentUserId: 10);

            var dupNombre = await service.UpdateAsync(2, new UpdateTipoDocumentoRequest
            {
                ClaveTipoDocumento = "IN",
                NombreTipoDocumento = "procedimientos",
                TiempoRevisionLimite = 365
            }, currentUserId: 10);

            // Assert
            Assert.Equal(-1, dupClave.Resultado);
            Assert.Contains("clave", dupClave.Mensaje, StringComparison.OrdinalIgnoreCase);

            Assert.Equal(-1, dupNombre.Resultado);
            Assert.Contains("nombre", dupNombre.Mensaje, StringComparison.OrdinalIgnoreCase);
        }

        [Fact]
        public async Task UpdateAsync_NotFound_ReturnsError()
        {
            // Arrange
            var db = TestDbContextFactory.CreateInMemoryContext(Guid.NewGuid().ToString());
            var service = new TipoDocumentoService(db);

            // Act
            var result = await service.UpdateAsync(999, new UpdateTipoDocumentoRequest
            {
                ClaveTipoDocumento = "XX",
                NombreTipoDocumento = "Inexistente",
                TiempoRevisionLimite = 365
            }, currentUserId: 10);

            // Assert
            Assert.Equal(-1, result.Resultado);
        }

        [Fact]
        public async Task CreateAsync_WhitespaceClaveOrNombre_ReturnsError()
        {
            // Arrange
            var db = TestDbContextFactory.CreateInMemoryContext(Guid.NewGuid().ToString());
            var service = new TipoDocumentoService(db);

            // Act
            var result = await service.CreateAsync(new CreateTipoDocumentoRequest
            {
                ClaveTipoDocumento = "   ",
                NombreTipoDocumento = "   ",
                TiempoRevisionLimite = 365
            }, currentUserId: 10);

            // Assert
            Assert.Equal(-1, result.Resultado);
            Assert.Contains("obligatorios", result.Mensaje, StringComparison.OrdinalIgnoreCase);
        }

        [Fact]
        public async Task CreateAsync_InvalidIdRevisionTecnica_ReturnsError()
        {
            // Arrange
            var db = TestDbContextFactory.CreateInMemoryContext(Guid.NewGuid().ToString());
            var service = new TipoDocumentoService(db);

            // Act
            var result = await service.CreateAsync(new CreateTipoDocumentoRequest
            {
                ClaveTipoDocumento = "PR",
                NombreTipoDocumento = "Procedimientos",
                TiempoRevisionLimite = 365,
                IdRevisionTecnica = 0
            }, currentUserId: 10);

            // Assert
            Assert.Equal(-1, result.Resultado);
            Assert.Contains("revisión técnica", result.Mensaje, StringComparison.OrdinalIgnoreCase);
        }

        [Fact]
        public async Task GetPagedAsync_CalculatesTotalPagesCorrectly()
        {
            // Arrange
            var db = TestDbContextFactory.CreateInMemoryContext(Guid.NewGuid().ToString());
            for (var i = 1; i <= 18; i++)
            {
                db.TiposDocumentos.Add(new TipoDocumento
                {
                    IdTipoDocumento = i,
                    ClaveTipoDocumento = $"T{i:00}",
                    NombreTipoDocumento = $"Tipo {i:00}",
                    IdEstatusTipoDocumento = true
                });
            }
            await db.SaveChangesAsync();

            var service = new TipoDocumentoService(db);

            // Act
            var page1 = await service.GetPagedAsync(null, 1, 10, "NombreTipoDocumento", "ASC");
            var page2 = await service.GetPagedAsync(null, 2, 10, "NombreTipoDocumento", "ASC");

            // Assert
            Assert.Equal(18, page1.TotalRecords);
            Assert.Equal(2, page1.TotalPages);
            Assert.Equal(10, page1.Items.Count);
            Assert.Equal(8, page2.Items.Count);
        }

        [Fact]
        public async Task GetActiveListAsync_ReturnsOnlyActiveOrdered()
        {
            // Arrange
            var db = TestDbContextFactory.CreateInMemoryContext(Guid.NewGuid().ToString());
            db.TiposDocumentos.AddRange(
                new TipoDocumento { IdTipoDocumento = 1, ClaveTipoDocumento = "PR", NombreTipoDocumento = "Procedimientos", IdEstatusTipoDocumento = true },
                new TipoDocumento { IdTipoDocumento = 2, ClaveTipoDocumento = "IN", NombreTipoDocumento = "Instructivos", IdEstatusTipoDocumento = true },
                new TipoDocumento { IdTipoDocumento = 3, ClaveTipoDocumento = "MN", NombreTipoDocumento = "Manuales", IdEstatusTipoDocumento = false }
            );
            await db.SaveChangesAsync();

            var service = new TipoDocumentoService(db);

            // Act
            var list = await service.GetActiveListAsync();

            // Assert
            Assert.Equal(2, list.Count);
            Assert.Equal("Instructivos", list[0].NombreTipoDocumento);
            Assert.Equal("Procedimientos", list[1].NombreTipoDocumento);
        }

        [Fact]
        public async Task GetByIdAsync_ExistingAndNotFound_ReturnsExpected()
        {
            // Arrange
            var db = TestDbContextFactory.CreateInMemoryContext(Guid.NewGuid().ToString());
            db.TiposDocumentos.Add(new TipoDocumento
            {
                IdTipoDocumento = 5,
                ClaveTipoDocumento = "MN",
                NombreTipoDocumento = "Manuales",
                IdEstatusTipoDocumento = true
            });
            await db.SaveChangesAsync();

            var service = new TipoDocumentoService(db);

            // Act
            var found = await service.GetByIdAsync(5);
            var missing = await service.GetByIdAsync(999);

            // Assert
            Assert.NotNull(found);
            Assert.Equal("MN", found!.ClaveTipoDocumento);
            Assert.Null(missing);
        }
    }
}
