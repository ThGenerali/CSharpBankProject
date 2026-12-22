using CSharpBankProject.src.BankConsole.Models;
using CSharpBankProject.src.BankConsole.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpBankProject.src.BankConsole.Data
{
    //The AccountRepository class is responsible for managing the accounts in the banking application. It implements the IAccountRepository interface, which defines the methods for accessing and manipulating account data.
    internal class AccountRepository : IAccountRepository
    {
        private JsonAccountRepository linkAccountJsonRepository = new JsonAccountRepository();

        public Account GetOwnAccount(Guid Id)
        {
            Account account = linkAccountJsonRepository.GetOwnAccount(Id);

            if (account != null)
            {
                return account;
            } else { throw new KeyNotFoundException("Account not found."); }
        }

        public Account GetTargetAccount(int AccountNumber)
        {
            Account account = linkAccountJsonRepository.GetTargetAccount(AccountNumber);

            if (account != null)
            {
                return account;
            }
            else { throw new KeyNotFoundException("Account not found."); }
        }

        public void AddAccount(Account account)
        {
            linkAccountJsonRepository.AddAccount(account);
        }

        public void UpdateAccount(Guid Id, string UpdateType, decimal updatedBalance = default, int updatedPin = default)
        {
            linkAccountJsonRepository.UpdateAccount(Id, UpdateType, updatedBalance, updatedPin);
        }

        //Generate a unique account number for a new account
        //This method generates a random 6-digit account number and checks if it already exists in the Accounts dictionary. If it does, it generates a new number until a unique one is found.
        public int GenerateAccountNumber()
        {
            Random random = new Random();
            int accountNumber;
            // Check if the generated account number already exists
            do
            {
                accountNumber = random.Next(100000, 999999);

            } while (linkAccountJsonRepository.GetTargetAccount(accountNumber) != null);
            return accountNumber;
        }

        public int GetAccountPin(Guid id)
        {
            Account? account = linkAccountJsonRepository.GetOwnAccount(id);
            if (account != null)
            { 
                return account.Pin;
            }
            else
            {
                throw new KeyNotFoundException("Account not found."); 
            }
        }
    }
}
