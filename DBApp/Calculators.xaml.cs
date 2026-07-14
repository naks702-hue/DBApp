using DBApp.LoginInfo;
using DBApp.Model;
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
        
        private readonly Register _register = new Register();
        public Calculators()
        {
            InitializeComponent();

        }
        private void loginButtonClick(object sender, RoutedEventArgs e)
        {
           

            try
            {
                User NewUser = new User()
                {
                    UserName = userNameBox.Text,
                    PassWord = passwordBox.Text,
                };
                bool sucess = _register.registerUser(NewUser);

                if (sucess)
                {
                    txtBoxSucess.Foreground = System.Windows.Media.Brushes.Green;
                    txtBoxSucess.Text = "login Successful";
                    ClearInputs();
                }
                else
                {
                    txtBoxSucess.Foreground = System.Windows.Media.Brushes.Red;
                    txtBoxSucess.Text = "login Unsuccessful";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error logins" + ex.Message);
            }
        

            //if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            //{
            //    MessageBox.Show("Enter username and password", "login error");
            //}


        }
        private void ClearInputs()
        {
            userNameBox.Clear();
            passwordBox.Clear();
        }
    }
        
}
