using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WpfMenu.Models;

namespace WpfMenu.Repositories
{
    public interface IMenuRepository
    {
        List<MenuOption> GetMenuOptions();
    }
}
