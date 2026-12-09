using CSharpBankProject.src.BankConsole.Models;
using CSharpBankProject.src.BankConsole.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpBankProject.src.BankConsole.Services
{
    internal class Services
    {
        private readonly UserRepository userRepository = new UserRepository();
        private readonly AccountRepository accountRepository = new AccountRepository();
        private RegisterService registerService;
        private LoginService loginService;
        private AccountServices accountService;

        public Services()
        {
            registerService = new RegisterService(userRepository, accountRepository);
            loginService = new LoginService(userRepository);
            accountService = new AccountServices(userRepository, accountRepository);
        }

        //Login methods
        private User LoginUser(string username, string password)
        {
            return loginService.Login(username, password);
        }

        public(string Username, string Balance) Login(string username, string password)
        {
            User user = LoginUser(username, password);
            accountService.StartSession(user, user.Id);
            return (user.Username, accountService.accountSession.Account.Balance.ToString("0.00"));
        }
        //End of Login methods

        //Register methods
        public bool VerifyUsername(string name, string surname)
        {
            return registerService.VerifyNameAndSurname(name, surname);
        }

        public bool RegisterPassword(string password, string confirmPassword)
        {
            return registerService.VerifyRegisterPassword(password, confirmPassword);
        }

        public void RegisterUser(string name, string username, string password, int pin)
        {
            registerService.RegisterUser(name, username, password, pin);
        }

        public bool VerifyPin(int pin)
        {
            return registerService.Verify4DigitPin(pin);
        }
        //End of Register methods

        //Account methods
        public string GetUserNameByAccountNumber(int accountNumber)
        {
            return accountService.GetUserNameByAccountNumber(accountNumber);
        }

        //Update to call a method and giving a type
        public void Deposit(decimal amount, int pin)
        {
            accountService.Transaction(0, amount, pin, "Deposit");
        }

        public void Withdraw(decimal amount, int pin)
        {
            accountService.Transaction(0, amount, pin, "Withdraw");
        }

        public void Transfer(int targetAccountNumber, decimal amount, int pin)
        {
            accountService.Transaction(targetAccountNumber, amount, pin, "Transfer");
        }
        //Update these 3

        public void UpdatePin(int currentPin, int newPin)
        {
            accountService.UpdatePin(currentPin, newPin);
        }

        public (string UserName, int AccountNumber, string Balance) DisplayAccountInfo(int pin)
        {
            return accountService.DisplayAccountInfo(pin);
        }

        public string GetUpdatedBalance()
        {
            return accountService.GetUpdatedBalance();
        }
        //End of Account methods
    }
}
