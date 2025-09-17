using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace Infociel.CustomControls
{
    public partial class BindablePasswordBox : UserControl
    {
        public static readonly DependencyProperty PasswordProperty =
            DependencyProperty.Register("Password", typeof(string), typeof(BindablePasswordBox),
                new FrameworkPropertyMetadata(string.Empty, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnPasswordPropertyChanged));

        public static readonly DependencyProperty IsPasswordVisibleProperty =
            DependencyProperty.Register("IsPasswordVisible", typeof(bool), typeof(BindablePasswordBox),
                new PropertyMetadata(false, OnIsPasswordVisibleChanged));

        public string Password
        {
            get { return (string)GetValue(PasswordProperty); }
            set { SetValue(PasswordProperty, value); }
        }

        public bool IsPasswordVisible
        {
            get { return (bool)GetValue(IsPasswordVisibleProperty); }
            set { SetValue(IsPasswordVisibleProperty, value); }
        }

        public BindablePasswordBox()
        {
            InitializeComponent();
            txtPassword.PasswordChanged += OnPasswordChanged;
        }

        private static void OnPasswordPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var passwordBox = d as BindablePasswordBox;
            if (passwordBox?.txtPassword != null)
            {
                var newValue = e.NewValue?.ToString() ?? string.Empty;
                if (passwordBox.txtPassword.Password != newValue)
                {
                    passwordBox.txtPassword.Password = newValue;
                }
            }
        }

        private static void OnIsPasswordVisibleChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var passwordBox = d as BindablePasswordBox;
            if (passwordBox?.txtPassword != null && passwordBox.txtPasswordVisible != null)
            {
                bool isVisible = (bool)e.NewValue;
                if (isVisible)
                {
                    // When showing password, sync from PasswordBox to TextBox
                    passwordBox.txtPasswordVisible.Text = passwordBox.txtPassword.Password ?? string.Empty;
                    passwordBox.txtPasswordVisible.Focus();
                    passwordBox.txtPasswordVisible.CaretIndex = passwordBox.txtPasswordVisible.Text.Length;
                }
                else
                {
                    // When hiding password, sync from TextBox to PasswordBox
                    passwordBox.txtPassword.Password = passwordBox.txtPasswordVisible.Text ?? string.Empty;
                    passwordBox.txtPassword.Focus();
                }
            }
        }

        private void OnPasswordChanged(object sender, RoutedEventArgs e)
        {
            if (txtPassword != null)
            {
                Password = txtPassword.Password ?? string.Empty;
            }
        }

        private void BtnTogglePassword_Click(object sender, RoutedEventArgs e)
        {
            IsPasswordVisible = !IsPasswordVisible;
        }
    }
}