using CSharpBankProject.src.BankConsole.Data;
using CSharpBankProject.src.BankConsole.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpBankProject.src.BankConsole.Services
{
    internal class RegisterService
    {
        private UserRepository UserRepository;
        private AccountRepository AccountRepository;

        public RegisterService(UserRepository userRepository, AccountRepository accountRepository)
        {
            this.UserRepository = userRepository;
            this.AccountRepository = accountRepository;
        }

        //Registration Methods
        //VerifyNameAndSurname method checks if the provided name and surname are valid for an existing user account. It verifies that the name and surname are not empty.
        public bool VerifyNameAndSurname(string name, string surname)
        {
            if (!string.IsNullOrEmpty(name) && !string.IsNullOrEmpty(surname)) { return true; }
            throw new InvalidOperationException("Name and surname must not be empty.");
        }

        //VerifyRegisterInfo method checks if the provided registration information (name, username, and password) is valid for creating a new user account. It verifies that the name and username are not empty and that the password meets certain criteria (e.g., minimum length).
        public bool VerifyRegisterPassword(string password, string confirmPassword)
        {
            if (confirmPassword == password) { return true; }
            throw new InvalidOperationException("Passwords do not match.");
        } 


        public void RegisterUser(string name, string username, string password, int pin)
        {
            Guid userId = Guid.NewGuid();
            User user = new User(userId, name, username, password);
            UserRepository.AddUser(user);
            CreateAccount(user, pin);
        }

        public void CreateAccount(User user, int pin)
        {
            int accountNumber = AccountRepository.GenerateAccountNumber();
            Account account = new Account(user.Id, accountNumber, 0m, pin);
            AccountRepository.AddAccount(account);
        }

        public bool Verify4DigitPin(int pin)
        {
            if (pin.ToString().Length == 4) { return true; }
            throw new InvalidOperationException("Invalid PIN. It must be 4 digits.");
        }
        //End of Registration Methods
    }
}
