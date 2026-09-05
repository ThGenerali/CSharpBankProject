using CSharpBankProject.src.BankConsole.Models;
using CSharpBankProject.src.BankConsole.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpBankProject.src.BankConsole.Interfaces
{
    internal interface IAccountRepository
    {
        Account? GetAccountByUserID(Guid userId);
        void AddAccount(Guid userId, Account account);
        void DeleteAccount(Guid userId); 
        void UpdateAccount(Guid userId, Account account);
    }
}
