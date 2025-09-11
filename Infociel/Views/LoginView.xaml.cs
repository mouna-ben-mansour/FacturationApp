using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Infociel.Services;

namespace Infociel.Views
{
    /// <summary>
    /// Logique d'interaction pour LoginView.xaml
    /// </summary>
    public partial class LoginView : Window
    {
        public LoginView()
        {
            InitializeComponent();
            InitializeLanguage();
            UpdateLanguageButtons();
          
        }
        private void InitializeLanguage()
        {
            LocalizationService.Instance.RegisterViewResources("LoginView");
            // Load saved language preference or use system default
            var savedLanguage = Properties.Settings.Default.Language;

            if (string.IsNullOrEmpty(savedLanguage))
            {
                // Use system language as default
                var systemLanguage = System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
                savedLanguage = systemLanguage == "fr" ? "fr-FR" : "en-US";
            }

            LocalizationService.Instance.SetLanguage(savedLanguage);
            UpdateLanguageButtons();
        }

        private void UpdateLanguageButtons()
        {
            var currentLanguage = LocalizationService.Instance.CurrentCulture.TwoLetterISOLanguageName;

            // Update button styles to show active language
            btnEnglish.Background = currentLanguage == "en" ?
                System.Windows.Media.Brushes.MediumSlateBlue :
                System.Windows.Media.Brushes.Transparent;

            btnFrench.Background = currentLanguage == "fr" ?
                System.Windows.Media.Brushes.MediumSlateBlue :
                System.Windows.Media.Brushes.Transparent;
        }

        private void btnEnglish_Click(object sender, RoutedEventArgs e)
        {
            SetLanguage("en-US");
        }

        private void btnFrench_Click(object sender, RoutedEventArgs e)
        {
            SetLanguage("fr-FR");
        }

        private void SetLanguage(string cultureCode)
        {
            LocalizationService.Instance.SetLanguage(cultureCode);
            UpdateLanguageButtons();

            // Save language preference
            Properties.Settings.Default.Language = cultureCode;
            Properties.Settings.Default.Save();
        }
        private void Window_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
            {
                DragMove();
            }
        }
        
        private void btnMinimize_Click(object sender, RoutedEventArgs e)
        {
           WindowState = WindowState.Minimized;
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
