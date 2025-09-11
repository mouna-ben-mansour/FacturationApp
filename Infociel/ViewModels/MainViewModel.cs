using Infociel.Models;
using Infociel.Resources;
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

        public NavigationViewModel Navigation { get; }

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
            Navigation = new NavigationViewModel();
            // Initialize commands
            LogoutCommand = new RelayCommand(Logout);
            ShowHelpCommand = new RelayCommand(ShowHelp);

        }

        #endregion

        private void LoadCurrentUserData()
        {
            var user = userRepository.GetByUsername(Thread.CurrentPrincipal.Identity.Name);
            if (user != null)
            {
                CurrentUserAccount.Username = user.Username;
                CurrentUserAccount.DisplayName = $"{MainViewResources.Welcome_Message} {user.FirstName} {user.LastName}";
                CurrentUserAccount.ProfilePicture = null;
            }
            else
            {
                CurrentUserAccount.DisplayName = MainViewResources.Invalid_UserMessage; 
              //  Application.Current.Shutdown();
            }
        }

        #region Commands

       
        public ICommand LogoutCommand { get; }
        public ICommand ShowHelpCommand { get; }

        #endregion

         

        #region Command Methods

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
                System.Windows.MessageBox.Show($"{MainViewResources.Error_Logout}: {ex.Message}",
                    $"{MainViewResources.Error_Logout_Title}",
                    System.Windows.MessageBoxButton.OK,
                    System.Windows.MessageBoxImage.Error);
            }
        }
        private void ShowHelp(object parameter)
        {
            // Implement help system
            var helpMessage = GetLocalizedString("Help_AboutApplication") ??
               $"{MainViewResources.Help_AboutApplication}";

            System.Windows.MessageBox.Show(helpMessage,
                GetLocalizedString("Help_Title") ?? $"{MainViewResources.Help_Title}",
                System.Windows.MessageBoxButton.OK,
                System.Windows.MessageBoxImage.Information);
        }
        #endregion

        #region Helper Methods
        
        private string GetLocalizedString(string key)
        {
            try
            {
                // Implement your localization logic here
                // This should match your existing localization system
                return MainViewResources.ResourceManager.GetString(key);
               // return null; // Placeholder - implement based on your localization system
            }
            catch
            {
                return null;
            }
        }
        
        #endregion

       
    
}

}
