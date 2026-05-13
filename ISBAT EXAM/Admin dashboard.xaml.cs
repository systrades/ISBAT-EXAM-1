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

// The Blank Page item template is documented at https://go.microsoft.com/fwlink/?LinkId=234238

namespace ISBAT_EXAM
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class Admin_dashboard : Page
    {
        public Admin_dashboard()
        {
            this.InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {

        }

        // Added to match the event hookup in the generated file (Admin dashboard.g.cs)
        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            // Navigate to the main/login page
            this.Frame?.Navigate(typeof(MainPage));

            // Clear the back stack so user cannot navigate back to the dashboard
            var frame = this.Frame;
            if (frame != null)
            {
                frame.BackStack.Clear();
            }
        }
    }
}
