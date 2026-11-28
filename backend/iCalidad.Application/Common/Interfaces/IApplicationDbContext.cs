using Microsoft.EntityFrameworkCore;
using iCalidad.Domain.Entities;

namespace iCalidad.Application.Common.Interfaces
{
    public interface IApplicationDbContext
    {
        DbSet<Empleado> Empleados { get; }
        DbSet<Rol> Roles { get; }
        DbSet<EmpleadoRol> EmpleadosRoles { get; }
        DbSet<Menu> Menus { get; }
        DbSet<Gerencia> Gerencias { get; }
        DbSet<Departamento> Departamentos { get; }
        DbSet<Puesto> Puestos { get; }
        DbSet<EmpleadoPuesto> EmpleadosPuestos { get; }
        DbSet<Normativa> Normativas { get; }
        DbSet<TipoDocumento> TiposDocumentos { get; }
        DbSet<Documento> Documentos { get; }
        DbSet<SolicitudDocumento> SolicitudesDocumentos { get; }
        DbSet<Requisito> Requisitos { get; }
        DbSet<Proceso> Procesos { get; }
        DbSet<SubProceso> SubProcesos { get; }

        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
