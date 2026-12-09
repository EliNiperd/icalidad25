using iCalidad.Application.Services;
using iCalidad.Domain.Entities;
using iCalidad.UnitTests.Common;

namespace iCalidad.UnitTests.Services
{
    public class MenuServiceTests
    {
        [Fact]
        public async Task GetMenuByEmployeeAsync_Role7Only_IncludesActiveParentAncestorsWithoutAdminSiblings()
        {
            var db = TestDbContextFactory.CreateInMemoryContext(Guid.NewGuid().ToString());

            db.EmpleadosRoles.Add(new EmpleadoRol { IdEmpleado = 10, IdRol = 7 });
            db.Menus.AddRange(
                new Menu { IdMenu = 1, NombreMenu = "Root", IdMenuPadre = 1, IdRol = 1, IdEstatusMenu = 1, OrdenMenu = 1 },
                new Menu { IdMenu = 150, NombreMenu = "Poder Documental", IdMenuPadre = 1, IdRol = 2, IdEstatusMenu = 1, OrdenMenu = 2 },
                new Menu { IdMenu = 11, NombreMenu = "Tipo Documento", IdMenuPadre = 150, IdRol = 2, IdEstatusMenu = 1, OrdenMenu = 1, Url = "/icalidad/documentos/tipos" },
                new Menu { IdMenu = 152, NombreMenu = "Solicitudes", IdMenuPadre = 150, IdRol = 2, IdEstatusMenu = 1, OrdenMenu = 2 },
                new Menu { IdMenu = 31, NombreMenu = "Mis Solicitudes", IdMenuPadre = 152, IdRol = 7, IdEstatusMenu = 1, OrdenMenu = 1, Url = "/icalidad/documentos/solicitudes" },
                new Menu { IdMenu = 12, NombreMenu = "Solicitudes Admin", IdMenuPadre = 152, IdRol = 2, IdEstatusMenu = 1, OrdenMenu = 2, Url = "/icalidad/documentos/solicitudes/admin" }
            );
            await db.SaveChangesAsync();

            var service = new MenuService(db);
            var result = await service.GetMenuByEmployeeAsync(10);

            var ids = result.Select(m => m.Id).ToList();
            Assert.Contains(1, ids);    // Root ancestor
            Assert.Contains(150, ids);  // Poder Documental ancestor
            Assert.Contains(152, ids);  // Solicitudes ancestor
            Assert.Contains(31, ids);   // Mis Solicitudes (Rol 7)
            Assert.DoesNotContain(11, ids); // Tipo Documento (Rol 2) no debe filtrarse
            Assert.DoesNotContain(12, ids); // Solicitudes Admin (Rol 2) no debe filtrarse
        }
    }
}
