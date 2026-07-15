using DBApp.LoginInfo;
using System;
using System.Collections.Generic;
using System.Security.RightsManagement;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;

namespace DBApp.Model
{
    public partial class User
    {
        public string UserName { get; set; }

        private string _password;
        public string PassWord
        {
            get => _password;
            set
            {
                // 1. Run the auto-generated regex check
                if (string.IsNullOrEmpty(value) || !PasswordValidator().IsMatch(value))
                {
                    MessageBox.Show("Please fill in the fields");
                }
                _password = value;
            }
        }

        // 2. The compiler writes the performance-optimized matching logic here at compile time
        [GeneratedRegex(@"^(?=.*[A-Za-z])(?=.*\d)(?=.*[^A-Za-z0-9\s]).{10}$")]
        private static partial Regex PasswordValidator();
    }

}


