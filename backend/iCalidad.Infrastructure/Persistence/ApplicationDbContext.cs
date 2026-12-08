using System.Reflection;
using Microsoft.EntityFrameworkCore;
using iCalidad.Domain.Entities;
using iCalidad.Application.Common.Interfaces;

namespace iCalidad.Infrastructure.Persistence
{
    public class ApplicationDbContext : DbContext, IApplicationDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Empleado> Empleados => Set<Empleado>();
        public DbSet<Rol> Roles => Set<Rol>();
        public DbSet<EmpleadoRol> EmpleadosRoles => Set<EmpleadoRol>();
        public DbSet<Menu> Menus => Set<Menu>();
        public DbSet<Gerencia> Gerencias => Set<Gerencia>();
        public DbSet<Departamento> Departamentos => Set<Departamento>();
        public DbSet<Puesto> Puestos => Set<Puesto>();
        public DbSet<EmpleadoPuesto> EmpleadosPuestos => Set<EmpleadoPuesto>();
        public DbSet<Normativa> Normativas => Set<Normativa>();
        public DbSet<TipoDocumento> TiposDocumentos => Set<TipoDocumento>();
        public DbSet<Documento> Documentos => Set<Documento>();
        public DbSet<SolicitudDocumento> SolicitudesDocumentos => Set<SolicitudDocumento>();
        public DbSet<SolicitudPuesto> SolicitudesPuestos => Set<SolicitudPuesto>();
        public DbSet<SolicitudFirma> SolicitudesFirmas => Set<SolicitudFirma>();
        public DbSet<Firma> Firmas => Set<Firma>();
        public DbSet<FirmaHistorial> FirmasHistorial => Set<FirmaHistorial>();
        public DbSet<FormatoArchivo> FormatosArchivos => Set<FormatoArchivo>();
        public DbSet<ConfiguracionDocumento> ConfiguracionesDocumentos => Set<ConfiguracionDocumento>();
        public DbSet<Requisito> Requisitos => Set<Requisito>();
        public DbSet<Proceso> Procesos => Set<Proceso>();
        public DbSet<SubProceso> SubProcesos => Set<SubProceso>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Aplica dinámicamente todas las configuraciones del ensamblado de Infraestructura
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
    }
}
