using CSharpBankProject.src.BankConsole.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpBankProject.src.BankConsole.Interfaces
{
    internal interface IUserRepository
    {
        User? GetUserByUsername(string username);
        void AddUser(Guid userId, User user);

    }
}
