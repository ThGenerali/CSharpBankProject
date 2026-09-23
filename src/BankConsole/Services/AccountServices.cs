using CSharpBankProject.src.BankConsole.Data;
using CSharpBankProject.src.BankConsole.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpBankProject.src.BankConsole.Services
{
    internal class AccountServices
    {
        private UserRepository userRepository = new UserRepository();
        private AccountRepository accountRepository = new AccountRepository();
        public class Session
        {
            public User User { get; }
            public Account Account { get; }

            public Session(User user, Account account)
            {
                User = user;
                Account = account;
            }
        }
        public Session accountSession;

        public void StartSession(User user, Guid id)
        {
            accountSession = new Session(user, accountRepository.GetOwnAccount(id));
        }

        public string GetUserNameByAccountNumber(int accountNumber)
        {
            var account = accountRepository.GetTargetAccount(accountNumber);
            if (account != null)
            {
                var user = userRepository.GetTargetUser(account.Id);
                return user.Username;
            }
            throw new KeyNotFoundException("Account not found.");
        }

        public void Deposit(decimal amount, int pin) { accountSession.Account.Deposit(amount, pin); }

        public void Withdraw(decimal amount, int pin) { accountSession.Account.Withdraw(amount, pin); }

        public void Transfer(int targetAccountNumber, decimal amount, int pin) { accountSession.Account.Transfer(targetAccountNumber, amount, pin); }

        public void UpdatePin(int currentPin, int newPin) { accountSession.Account.UpdatePin(currentPin, newPin); }


        public (string UserName, int AccountNumber, string Balance) DisplayAccountInfo(int pin)
        {
            var accountInfo = accountSession.Account.DisplayAccountInfo(pin);
            if (accountInfo != default)
            {
                return (accountInfo.UserName, accountInfo.AccountNumber, accountInfo.Balance);
            }
            else { throw new UnauthorizedAccessException("Invalid PIN."); }
        }

        public string GetUpdatedBalance() { return accountSession.Account.Balance.ToString("0.00"); }
    }
}
}
