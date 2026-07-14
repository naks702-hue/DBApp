using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;

namespace DBApp.LoginInfo
{
    internal class Register
    {

        public bool registerUser(string username, string password)
        {
           
            string pattern = "^(?=.*[A-Za-z])(?=.*\\d)(?=.*[^A-Za-z0-9\\s]).{10}$";

            Match match = Regex.Match(password,pattern);
            if (match.Success)
            {
                MessageBox.Show("password match successful");
                return true;
     
            }
            if (username.Length >5)
            {
                MessageBox.Show("username length correct");
            }
            return true;
        }
        
       
    }


}
