using CSharpBankProject.src.BankConsole.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpBankProject.src.BankConsole.Data
{
    internal class JsonUserRepository : IUserRepository
    {
        public JsonUserRepository() { }
        public User? GetUserByUsername(string username)
        {
            throw new NotImplementedException();
        }
        public void AddUser(Guid userId, User user)
        {
            throw new NotImplementedException();
        }
    }
}
