using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WpfMenu.Models;
using WpfMenu.Repositories;

namespace WpfMenu.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        private readonly IMenuRepository _repo = new MenuRepository();

        [ObservableProperty]
        private ObservableCollection<MenuOption> menuOption = new();

        public MainViewModel(IMenuRepository repo)
        {
            _repo = repo;
            LoadMenu();

        }
        private void LoadMenu()
        {
            MenuOption.Clear();

            foreach (var item in _repo.GetMenuOptions())
            {
                MenuOption.Add(item);
            }
        }
    }
}
