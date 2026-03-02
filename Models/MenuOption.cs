using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfMenu.Models
{
    public class MenuOption
    {
        public string title { get; set; }
        public string description { get; set; }

        public string icon { get; set; }

        public MenuOption(string t, string d, string i)
        {
            title = t;
            description = d;
            icon = i;
        }
    }
}
