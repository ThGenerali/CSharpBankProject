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

        Account? GetOwnAccount(Guid Id);
        Account? GetTargetAccount(int AccountNumber);
        void AddAccount(Account account);
        void UpdateAccount(Guid Id, string UpdateType, decimal updatedBalance = default, int updatedPin = default);
    }
}
