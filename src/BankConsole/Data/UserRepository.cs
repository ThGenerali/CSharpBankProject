using CSharpBankProject.src.BankConsole.Models;
using CSharpBankProject.src.BankConsole.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpBankProject.src.BankConsole.Data
{
    //UserRepository class is responsible for managing user accounts in the banking application. It maintains a collection of user accounts and provides methods to add, retrieve, and manage user data.
    internal class UserRepository : IUserRepository
    {
        private JsonUserRepository linkUserJsonRepository = new JsonUserRepository();

        public User? GetOwnUser(string username, string password)
        {
            User? user = linkUserJsonRepository.GetOwnUser(username, password);

            if (user != null)
            {
                return user;
            }
            else
            {
                throw new KeyNotFoundException("User not found.");
            }
        }

        public User? GetTargetUser(Guid Id)
        {
            User? user = linkUserJsonRepository.GetTargetUser(Id);

            if (user != null)
            {
                return user;
            }
            else
            {
                throw new KeyNotFoundException("User not found.");
            }
        }

        public void AddUser(User user)
        {
            linkUserJsonRepository.AddUser(user);
        }
    }
}
                                                