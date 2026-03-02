using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WpfMenu.Models;

namespace WpfMenu.Repositories
{
    public class MenuRepository : IMenuRepository
    {
        private readonly List<MenuOption> menuOption = new();

        public List<MenuOption> GetMenuOptions()
        {
            menuOption.Clear();

            menuOption.Add(new MenuOption("Inicio", "Regresar al menú", "/Assets/Inicio.png"));
            menuOption.Add(new MenuOption("Proyectos", "Lista de proyectos actuales", "/Assets/Proyectos.png"));
            menuOption.Add(new MenuOption("Tareas", "Tareas pendientes", "/Assets/Pendientes.png"));
            menuOption.Add(new MenuOption("Usuarios", "Administradores y usuarios", "/Assets/User.png"));
            menuOption.Add(new MenuOption("Calendario", "Recordatorios de tareas pendientes", "/Assets/Calendario.png"));
            menuOption.Add(new MenuOption("Configuración", "Modo Oscuro, etc...", "/Assets/Config.png"));

            return menuOption;
        }
    }
}
