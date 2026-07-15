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
      
        private readonly Dictionary<string, string> _loginDetails = new Dictionary<string, string>();
        public bool registerUser(User user)


        {
            //if the field is empty  and user or store exists
            if(string.IsNullOrWhiteSpace(user.UserName) || string.IsNullOrWhiteSpace(user.PassWord))
            {
                 //prompt user to enter valid details// field cannot be empty
                return false;
            }
            //if all fields are populate please add detail to dictionary
            return _loginDetails.TryAdd(user.UserName, user.PassWord);
        }
        
     public bool verifyLogins(string userName, string password) 
        {
            if(_loginDetails.TryGetValue(userName, out var storedPassword))
            {
                return storedPassword == password;
            }
            return false;
        }
    }


}
