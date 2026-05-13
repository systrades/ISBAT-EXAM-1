using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Controls.Primitives;
using Windows.UI.Xaml.Data;
using Windows.UI.Xaml.Input;
using Windows.UI.Xaml.Media;
using Windows.UI.Xaml.Navigation;

// The Blank Page item template is documented at https://go.microsoft.com/fwlink/?LinkId=402352&clcid=0x409

namespace ISBAT_EXAM
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class MainPage : Page
    {
        public MainPage()
        {
            this.InitializeComponent();
        }


        private void Reset_Click(object sender, RoutedEventArgs e)
        {
            
            usernamebox.Text = string.Empty;
            passwordbox.Text = string.Empty;
            rolebox.SelectedIndex = -1;
            ErrorTextBlock.Text = string.Empty;

        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
           
            string username = usernamebox.Text?.Trim();
            string password = passwordbox.Text;
            var roleItem = rolebox.SelectedItem as ComboBoxItem;
            string role = roleItem?.Content?.ToString();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(role))
            {
                ErrorTextBlock.Text = "Please fill all fields.";

            }
else if (string.IsNullOrEmpty(username))
            {
                ErrorTextBlock.Text = "Invalid Username,Password or Role.";
            }
            else if (string.IsNullOrEmpty(password))
            {
                ErrorTextBlock.Text = "Invalid Username,Password or Role.";
            }
            else if (string.IsNullOrEmpty(role))
            {
                ErrorTextBlock.Text = "Invalid Username, Password or Role ";
            }



            else if (role == "Admin" && username == "admin" && password == "admin")
            {
                this.Frame?.Navigate(typeof(Admin_dashboard));

            }

            else if (role == "Inspector" && username == "inspector" && password == "inspector")
            {
                this.Frame?.Navigate(typeof(Inspector_dashboard));

            }

            else if (role == "QuizUser" && username == "quiz" && password == "quiz")
            {
                this.Frame?.Navigate(typeof(License_page));

            }
            else
            {



                ErrorTextBlock.Text = "Invalid credentials for the selected role.";
            }
        }

        private void login_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
