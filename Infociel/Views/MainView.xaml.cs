using Infociel.Services;
using Infociel.ViewModels;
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


namespace Infociel.Views
{
    /// <summary>
    /// Interaction logic for MainView.xaml
    /// </summary>
    public partial class MainView : Window
    {
       
            public MainView()
            {
            LocalizationService.Instance.RegisterViewResources("MainView");
            InitializeComponent();
                InitializeLanguage();
                UpdateLanguageButtons();
          

        }

            #region Window Controls

            private void Window_MouseDown(object sender, MouseButtonEventArgs e)
            {
                if (e.LeftButton == MouseButtonState.Pressed)
                    DragMove();
            }

            private void btnMinimize_Click(object sender, RoutedEventArgs e)
            {
                WindowState = WindowState.Minimized;
            }

            private void btnMaximize_Click(object sender, RoutedEventArgs e)
            {
                if (WindowState == WindowState.Maximized)
                {
                    WindowState = WindowState.Normal;
                    btnMaximize.Content = "□";
                }
                else
                {
                    WindowState = WindowState.Maximized;
                    btnMaximize.Content = "❐";
                }
            }

            private void btnClose_Click(object sender, RoutedEventArgs e)
            {
                // You might want to add confirmation dialog here
                var result = MessageBox.Show(
                    "Êtes-vous sûr de vouloir fermer l'application?",
                    "Confirmation",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    Application.Current.Shutdown();
                }
            }

        #endregion

        #region Language Selection
        private void InitializeLanguage()
        {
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

        #endregion

        #region Window Events

     

            private void Window_StateChanged(object sender, EventArgs e)
            {
                // Update maximize button content based on window state
                if (WindowState == WindowState.Maximized)
                {
                    btnMaximize.Content = "❐";
                }
                else
                {
                    btnMaximize.Content = "□";
                }
            }

            #endregion

            #region Helper Methods

            protected override void OnSourceInitialized(EventArgs e)
            {
                base.OnSourceInitialized(e);

                // Additional window initialization if needed
                // You can add window placement logic here
            }

            private void Window_SizeChanged(object sender, SizeChangedEventArgs e)
            {
                // Handle window size changes if needed
                // Useful for responsive design adjustments
            }

        private bool IsMaximize = false;
        private void Border_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ClickCount == 2)
            {
                if (IsMaximize)
                {
                    this.WindowState = WindowState.Normal;
                    this.Width = 1080;
                    this.Height = 720;

                    IsMaximize = false;
                }
                else
                {
                    this.WindowState = WindowState.Maximized;

                    IsMaximize = true;
                }
            }
        }

        private void Border_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left)
            {
                this.DragMove();
            }
        }
    }

    #endregion


    
}
