using Infociel.Models;
using Infociel.Properties;
using Infociel.Repositories;
using Infociel.Views;
using Infociel.Infrastructure;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;


namespace Infociel.ViewModels
{
    public class MainViewModel: ViewModelBase
    {
        //Fields
        private UserAccountModel _currentUserAccount;
        private IUserRepository userRepository;
        private object _currentViewModel;
        private string _currentSection;

        public UserAccountModel CurrentUserAccount
        {
            get
            {
                return _currentUserAccount;
            }

            set
            {
                _currentUserAccount = value;
                OnPropertyChanged(nameof(CurrentUserAccount));
            }
        }

        #region Constructor

        public MainViewModel()
        {
            userRepository = new UserRepository();
            CurrentUserAccount = new UserAccountModel();
            LoadCurrentUserData();
        
       
            // Initialize commands
            NavigateCommand = new RelayCommand(Navigate);
            LogoutCommand = new RelayCommand(Logout);
            ShowHelpCommand = new RelayCommand(ShowHelp);

            // Set default values
            CurrentSection = "Dashboard";
        }

        #endregion

        private void LoadCurrentUserData()
        {
            var user = userRepository.GetByUsername(Thread.CurrentPrincipal.Identity.Name);
            if (user != null)
            {
                CurrentUserAccount.Username = user.Username;
                CurrentUserAccount.DisplayName = $"{Resources.Welcome_Message} {user.FirstName} {user.LastName}";
                CurrentUserAccount.ProfilePicture = null;
            }
            else
            {
                CurrentUserAccount.DisplayName = Resources.Invalid_UserMessage; 
              //  Application.Current.Shutdown();
            }
        }
        public object CurrentViewModel
        {
            get => _currentViewModel;
            set
            {
                _currentViewModel = value;
                OnPropertyChanged(nameof(CurrentViewModel));
            }
        }

        public string CurrentSection
        {
            get => _currentSection;
            set
            {
                _currentSection = value;
                OnPropertyChanged(nameof(CurrentSection));
                OnPropertyChanged(nameof(SectionTitle));
            }
        }

        public string SectionTitle => GetSectionTitle(_currentSection);

        #region Commands

        public ICommand NavigateCommand { get; }
        public ICommand LogoutCommand { get; }
        public ICommand ShowHelpCommand { get; }

        #endregion

         

        #region Command Methods

        private void Navigate(object parameter)
        {
            if (parameter is string section)
            {
                CurrentSection = section;
                CurrentViewModel = CreateViewModelForSection(section);
            }
        }
        private void Logout(object parameter)
        {
            try
            {
                // Implement logout logic
                // Clear current user
                CurrentUserAccount = null;

                // Navigate back to login
                var loginView = new LoginView();
                loginView.Show();

                // Close current main view
                var mainView = System.Windows.Application.Current.MainWindow;
                if (mainView != null)
                {
                    mainView.Close();
                }
            }
            catch (Exception ex)
            {
                // Handle logout error
                System.Windows.MessageBox.Show($"{Resources.Error_Logout}: {ex.Message}",
                    $"{ Resources.Error_Logout_Title}",
                    System.Windows.MessageBoxButton.OK,
                    System.Windows.MessageBoxImage.Error);
            }
        }
        private void ShowHelp(object parameter)
        {
            // Implement help system
            var helpMessage = GetLocalizedString("Help_AboutApplication") ??
               $"{Resources.Help_AboutApplication}";

            System.Windows.MessageBox.Show(helpMessage,
                GetLocalizedString("Help_Title") ?? $"{Resources.Help_Title}",
                System.Windows.MessageBoxButton.OK,
                System.Windows.MessageBoxImage.Information);
        }
        #endregion

        #region Helper Methods

        private object CreateViewModelForSection(string section)
        {
            // Create appropriate ViewModel based on section
            switch (section)
            {
                case "File":
                    // return new FileViewModel();
                    return CreatePlaceholderViewModel("File Management");

                case "Products":
                    // return new ProductsViewModel();
                    return CreatePlaceholderViewModel("Products Management");

                case "Clients":
                    // return new ClientsViewModel();
                    return CreatePlaceholderViewModel("Clients Management");

                case "Suppliers":
                    // return new SuppliersViewModel();
                    return CreatePlaceholderViewModel("Suppliers Management");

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

        private string GetSectionTitle(string section)
        {
            var key = $"Menu_{section}";
            return GetLocalizedString(key) ?? section;
        }

        private string GetLocalizedString(string key)
        {
            try
            {
                // Implement your localization logic here
                // This should match your existing localization system
                // Example: return Resources.ResourceManager.GetString(key);
                return null; // Placeholder - implement based on your localization system
            }
            catch
            {
                return null;
            }
        }

        #endregion

        #region INotifyPropertyChanged Implementation

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        #endregion
    
}

}
