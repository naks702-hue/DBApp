using DBApp.LoginInfo;
using System;
using System.Collections.Generic;
using System.Security.RightsManagement;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Controls;

namespace DBApp.Model
{
    public class User
    {
        Register register = new Register();
       public string _password;
        public string UserName { get; set; }
        public string PassWord
        {
            get =>_password;
            set
            {
                if (string.IsNullOrEmpty(value)) return;
            }
        }
        [GeneratedRegex("^(?=.*[A-Za-z])(?=.*\\d)(?=.*[^A-Za-z0-9\\s]).{10}$")]
      
    }
}
