using CSharpBankProject.src.BankConsole.Data;
using CSharpBankProject.src.BankConsole.Models;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static CSharpBankProject.src.BankConsole.Services.LoginService;

namespace CSharpBankProject.src.BankConsole.Services
{
    internal class LoginService
    {
        private UserRepository userRepository = new UserRepository();

        //Login Methods
        public User Login(string username, string password)
        {
            //System is lookgig for username.trim() Need fix this problem (username keeps all togheter and rty to search the username normal and then verify the login
            User user = userRepository.GetOwnUser(username.Trim(), password);
            if (user != null)
            {
                return user;
            }
            throw new UnauthorizedAccessException("Invalid Credentials.");

        }
        //End of Login Methods
    }
}
