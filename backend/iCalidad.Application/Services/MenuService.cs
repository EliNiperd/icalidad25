using Microsoft.EntityFrameworkCore;
using iCalidad.Application.Common.Interfaces;
using iCalidad.Application.DTOs;
using iCalidad.Domain.Entities;

namespace iCalidad.Application.Services
{
    public class MenuService : IMenuService
    {
        private readonly IApplicationDbContext _context;

        public MenuService(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<MenuItemDto>> GetMenuByEmployeeAsync(int employeeId)
        {
            // 1. Obtener los IDs de roles asignados al empleado
            var roleIds = await _context.EmpleadosRoles
                .AsNoTracking()
                .Where(er => er.IdEmpleado == employeeId)
                .Select(er => er.IdRol)
                .ToListAsync();

            if (!roleIds.Any())
            {
                return new List<MenuItemDto>();
            }

            // 2. Obtener todos los menús activos (1 = Activo, 2 = Visible especial)
            var activeMenus = await _context.Menus
                .AsNoTracking()
                .Where(m => m.IdEstatusMenu == 1 || m.IdEstatusMenu == 2)
                .ToListAsync();

            var activeById = activeMenus.ToDictionary(m => m.IdMenu);

            // 3. Filtrar menús autorizados directamente por los roles del empleado
            var authorizedMenus = activeMenus
                .Where(m => roleIds.Contains(m.IdRol))
                .ToList();

            // 4. Incluir automáticamente nodos padre activos (IdMenuPadre) para que el árbol
            //    siempre se construya completo aunque el nodo contenedor tenga otro IdRol
            var included = new Dictionary<int, Menu>();
            foreach (var menu in authorizedMenus)
            {
                var current = menu;
                var guard = 0;
                while (current != null && guard < 15)
                {
                    guard++;
                    if (!included.TryAdd(current.IdMenu, current))
                    {
                        break;
                    }

                    if (!current.IdMenuPadre.HasValue || current.IdMenuPadre.Value == current.IdMenu)
                    {
                        break;
                    }

                    activeById.TryGetValue(current.IdMenuPadre.Value, out current);
                }
            }

            return included.Values
                .OrderBy(m => m.OrdenMenu)
                .ThenBy(m => m.IdMenu)
                .Select(m => new MenuItemDto
                {
                    Id = m.IdMenu,
                    Nombre = m.NombreMenu,
                    Icono = m.Icono ?? string.Empty,
                    Ruta = m.Url ?? string.Empty,
                    IdPadre = m.IdMenuPadre ?? 0,
                    Orden = m.OrdenMenu
                })
                .ToList();
        }
    }
}
