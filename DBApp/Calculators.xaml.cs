using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace DBApp
{

    public partial class Calculators : Window
    {


        public Calculators()
        {
            InitializeComponent();

        }
        private void loginButtonClick(object sender, RoutedEventArgs e)
        {
            string username = userNameBox.Text;
            string password = passwordBox.Text;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Enter username and password", "login error");
            }


        }
    }
        
}
