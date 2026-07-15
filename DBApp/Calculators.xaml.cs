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
            string username = userNameBox.Text;
            string password = passwordBox.Text;

            try
            { 
                bool sucess = _register.verifyLogins(username, password);

                if (sucess)
                {
                 
                    txtBoxSucess.Foreground = System.Windows.Media.Brushes.Green;
                    txtBoxSucess.Text = "login Successful";
                    ClearInputs();
                    MainWindow window = new MainWindow();
                    window.Show();
                    this.Close();

                }
                else
                {
                    txtBoxSucess.Foreground = System.Windows.Media.Brushes.Red;
                    txtBoxSucess.Text = "login Unsuccessful";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error logins: " + ex.Message);
            }


        }
        private void ClearInputs()
        {
            userNameBox.Clear();
            passwordBox.Clear();
        }

      private void registerClick(object sender, RoutedEventArgs ew)
        {

            string username = userNameBox.Text;
            string password = passwordBox.Text;
            var NewUser = new User()
            {
                UserName = username,
                PassWord = password
            };
         
            try
            {

                bool sucess = _register.registerUser(NewUser);

                if (sucess)
                {
                    txtBoxSucess.Foreground = System.Windows.Media.Brushes.Green;
                    txtBoxSucess.Text = "registration successful";


                    ClearInputs();
                }
                else
                {
                    txtBoxSucess.Foreground = System.Windows.Media.Brushes.Red;
                    txtBoxSucess.Text = "registration Unsuccessful";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error logins: " + ex.Message);
            }
        }
    }

   
        
}
