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

namespace WPF_BlazeWear
{
    /// <summary>
    /// Interaction logic for LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {
        private bool passwordVisible = false;

        public LoginWindow()
        {
            InitializeComponent();
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void DragWindow(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
                this.DragMove();
        }

        // Toggle password visibility: show/hide text box and sync values
        private void BtnShowPwd_Click(object sender, RoutedEventArgs e)
        {
            if (!passwordVisible)
            {
                // show plain text
                TxtPasswordVisible.Text = TxtPassword.Password;
                TxtPasswordVisible.Visibility = Visibility.Visible;
                TxtPassword.Visibility = Visibility.Collapsed;
                passwordVisible = true;
                BtnShowPwd.Content = "🙈"; // change icon
            }
            else
            {
                // hide plain text
                TxtPassword.Password = TxtPasswordVisible.Text;
                TxtPasswordVisible.Visibility = Visibility.Collapsed;
                TxtPassword.Visibility = Visibility.Visible;
                passwordVisible = false;
                BtnShowPwd.Content = "👁";
            }
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            string user = TxtUsername.Text?.Trim() ?? "";
            string pass = passwordVisible ? TxtPasswordVisible.Text : TxtPassword.Password;

            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
            {
                MessageBox.Show("Please enter username and password.", "Login", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Demo authentication: accept any credentials or add your own logic
            // Example accepted demo credentials:
            if (user == "admin" && pass == "1234")
            {
                MessageBox.Show("Login successful!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                this.DialogResult = true;
                this.Close();
            }
            else
            {
                MessageBox.Show("Incorrect username or password.", "Login failed", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Signup_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Sign up flow not implemented yet.", "Sign up");
        }
    }
}
