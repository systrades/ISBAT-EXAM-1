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
    public sealed partial class License_page : Page
    {
        public License_page()
        {
            this.InitializeComponent();
        }

        // Added event handler referenced from generated file (License page.g.cs)
        private void Back_Click(object sender, RoutedEventArgs e)
        {
            // Navigate back if possible. Adjust behavior as needed.
            if (this.Frame != null && this.Frame.CanGoBack)
            {
                this.Frame.GoBack();
            }
        }



        private void Button_Click_1(object sender, RoutedEventArgs e)
        {

        }

        private void Quiz_Click(object sender, RoutedEventArgs e)

        {
            this.Frame.Navigate(typeof(Quiz_categories));

        }
    }
}
