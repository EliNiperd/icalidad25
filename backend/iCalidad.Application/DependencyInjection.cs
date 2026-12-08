using Microsoft.Extensions.DependencyInjection;
using iCalidad.Application.Common.Interfaces;
using iCalidad.Application.Services;

namespace iCalidad.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddScoped<IAuthenticationService, AuthenticationService>();
            services.AddScoped<IMenuService, MenuService>();
            services.AddScoped<IGerenciaService, GerenciaService>();
            services.AddScoped<IDepartamentoService, DepartamentoService>();
            services.AddScoped<IPuestoService, PuestoService>();
            services.AddScoped<IEmpleadoService, EmpleadoService>();
            services.AddScoped<INormativaService, NormativaService>();
            services.AddScoped<ITipoDocumentoService, TipoDocumentoService>();
            services.AddScoped<ISolicitudService, SolicitudService>();
            services.AddScoped<IRequisitoService, RequisitoService>();
            services.AddScoped<IProcesoService, ProcesoService>();
            return services;
        }
    }
}
