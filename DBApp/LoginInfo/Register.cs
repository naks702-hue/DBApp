using DBApp.Model;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;

namespace DBApp.LoginInfo
{
    internal class Register
    {
        Login login = new Login();
        //holds register users
        private readonly Dictionary<string, string> _loginDetails = new Dictionary<string, string>();
        public bool registerUser(User user)


        {
            //if the field is empty  and user or store exists
            if(string.IsNullOrWhiteSpace(user.UserName))
            {
                 //prompt user to enter valid details// field cannot be empty
                return false;
            }
            if (_loginDetails.ContainsKey(user.UserName))
                _loginDetails.Add(user.UserName, user.PassWord);
           
            return true;
        }
        
       private bool verifyLogins(string userName, string password) 
        {
            if(_loginDetails.TryGetValue(userName, out string storedPassword))
            {
                return storedPassword == password;
            }
            return false;
        }
    }


}
