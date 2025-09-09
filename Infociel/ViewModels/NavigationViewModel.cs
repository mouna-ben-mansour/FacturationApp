using Infociel.Infrastructure;
using Infociel.Models;
using Infociel.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Infociel.ViewModels
{
    public class NavigationViewModel: ViewModelBase
    {
        private object _currentViewModel;

        public object CurrentViewModel
        {
            get => _currentViewModel;
            set
            {
                _currentViewModel = value;
                OnPropertyChanged(nameof(CurrentViewModel));
            }
        }

        public NavigationViewModel()
        {
            NavigateCommand = new RelayCommand(Navigate);
            CurrentViewModel= new FileViewModel();
        }

        public ICommand NavigateCommand { get; }

        private void Navigate(object parameter)
        {
            if (parameter is string section)
            {
                CurrentViewModel = CreateViewModelForSection(section);
            }
        }

        private object CreateViewModelForSection(string section)
        {
            // Create appropriate ViewModel based on section
            switch (section)
            {
                case "File":
                    return new FileViewModel();

                case "Products":
                    return new ProductViewModel();

                case "Clients":
                    return new ClientViewModel(new ClientRepository());

                case "Users":
                    return new UserViewModel(new UserRepository());

                case "Finance":
                    // return new FinanceViewModel();
                    return CreatePlaceholderViewModel("Finance Management");

                case "GeneralExpenses":
                    // return new GeneralExpensesViewModel();
                    return CreatePlaceholderViewModel("General Expenses");

                case "Tools":
                    // return new ToolsViewModel();
                    return CreatePlaceholderViewModel("Tools & Utilities");

                case "Accounting":
                    // return new AccountingViewModel();
                    return CreatePlaceholderViewModel("Accounting");

                case "Windows":
                    // return new WindowsViewModel();
                    return CreatePlaceholderViewModel("Window Management");

                default:
                    return null; // This will show the default welcome template
            }
        }

        private object CreatePlaceholderViewModel(string sectionName)
        {
            // Temporary placeholder until you create specific ViewModels
            return new PlaceholderViewModel { SectionName = sectionName };
        }

    }
}
