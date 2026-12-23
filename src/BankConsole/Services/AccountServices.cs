using CSharpBankProject.src.BankConsole.Data;
using CSharpBankProject.src.BankConsole.Interfaces;
using CSharpBankProject.src.BankConsole.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace CSharpBankProject.src.BankConsole.Services
{
    internal class AccountServices
    {
        private UserRepository UserRepository;
        private AccountRepository AccountRepository;

        public AccountServices(UserRepository userRepository, AccountRepository accountRepository)
        {
            this.UserRepository = userRepository;
            this.AccountRepository = accountRepository;
        }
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
            accountSession = new Session(user, AccountRepository.GetOwnAccount(id));
        }

        public string GetUserNameByAccountNumber(int accountNumber)
        {
            var account = AccountRepository.GetTargetAccount(accountNumber);
            if (account != null)
            {
                var user = UserRepository.GetTargetUser(account.Id);
                return user.Username;
            }
            throw new KeyNotFoundException("Account not found.");
        }

        //build one transaction method with enum to get a type of transaction and then select the way method will perform. 
        public void Transaction(int targetAccountNumber, decimal amount, int pin, string type) 
        {
            switch (type)
            {
                case "Deposit":
                    if(VerifyNeededTransactionData(false, true, 0, pin, "pin"))
                    { 
                        accountSession.Account.Deposit(amount);
                        AccountRepository.UpdateAccount(accountSession.Account.Id, "Balance", updatedBalance: accountSession.Account.Balance);
                        Console.WriteLine($"Deposit of {amount} successful. New balance: {accountSession.Account.Balance.ToString("0.00")}");
                        Thread.Sleep(2000); // Wait for 2 seconds before returning to the main menu
                    }
                    break;

                case "Withdraw":
                    if (VerifyNeededTransactionData(true, true, amount, pin, "both"))
                    {
                        accountSession.Account.Withdraw(amount);
                        AccountRepository.UpdateAccount(accountSession.Account.Id, "Balance", updatedBalance: accountSession.Account.Balance);
                        Console.WriteLine($"Withdrawal of {amount} successful. New balance: {accountSession.Account.Balance.ToString("0.00")}");
                        Thread.Sleep(2000);// Wait for 2 seconds before returning to the main menu
                    }
                    break;

                case "Transfer":
                    if (accountSession.Account.AccountNumber == targetAccountNumber)
                    {
                        throw new InvalidOperationException("Cannot transfer to the same account.");
                    }
                    if (VerifyNeededTransactionData(true, true, amount, pin, "both"))
                    {
                        var targetAccount = AccountRepository.GetTargetAccount(targetAccountNumber);
                        if (targetAccount == null)
                        {
                            throw new KeyNotFoundException("Target account not found.");
                        }
                        if (accountSession.Account.Pin == pin)
                        {
                            User targetUser = UserRepository.GetTargetUser(targetAccount.Id);
                            //withdraw accountsession deposit targetaccount
                            accountSession.Account.Withdraw(amount);
                            AccountRepository.UpdateAccount(accountSession.Account.Id, "Balance", updatedBalance: accountSession.Account.Balance);
                            targetAccount.Deposit(amount);
                            AccountRepository.UpdateAccount(targetAccount.Id, "Balance", updatedBalance: targetAccount.Balance);
                            Console.WriteLine($"Tansfer of {amount} to {targetUser.Username} successful! New balance: {accountSession.Account.Balance.ToString("0.00")}.");
                            Thread.Sleep(2000);// Wait for 2 seconds before returning to the main menu
                        }
                    }
                    break;
            }
        }

        public bool VerifyNeededTransactionData(bool amountVerify, bool pinVerify, decimal amount, int pin, string verifyingType)
        {
            switch(verifyingType)
            {
                case "amount":
                    if (amountVerify)
                    {
                        if (accountSession.Account.Balance >= amount)
                        {
                            return true;
                        }
                        else
                        {
                            throw new InvalidOperationException("Amount is great than balance.");
                        }
                    }
                    break;

                case "pin":
                    if (pinVerify)
                    {
                        if (accountSession.Account.Pin == pin)
                        {
                            return true;
                        }
                        else
                        {
                            throw new UnauthorizedAccessException("Invalid PIN.");
                        }
                    }
                    break;

                case "both":
                    if (amountVerify)
                    {
                        if (accountSession.Account.Balance >= amount)
                        {
                            if (pinVerify)
                            {
                                if (accountSession.Account.Pin == pin)
                                {
                                    return true;
                                }
                                else
                                {
                                    throw new UnauthorizedAccessException("Invalid PIN.");
                                }
                            }
                        }
                        else
                        {
                            throw new InvalidOperationException("Amount is great than balance.");
                        }
                    }
                    break;
            }
            throw new Exception("Verify operation went wrong! Please, try again."); 
        }
        public void UpdatePin(int currentPin, int newPin) 
        { 
            if(currentPin == accountSession.Account.Pin && currentPin != newPin)
            {
                accountSession.Account.UpdatePin(newPin, accountSession.Account);
                AccountRepository.UpdateAccount(accountSession.Account.Id, "PIN", updatedPin: accountSession.Account.Pin);
                Console.WriteLine("Your PIN has been updated!");
                Thread.Sleep(2000); // Wait for 2 seconds before returning to the main menu    
            }
            else if (currentPin == newPin)
            { throw new InvalidOperationException("Your PIN is already it."); } 
            else
            { throw new UnauthorizedAccessException("Invalid Credentials!"); }
            
        }


        public (string UserName, int AccountNumber, string Balance) DisplayAccountInfo(int pin)
        {
            if (pin == accountSession.Account.Pin)
            {
                return (accountSession.User.Username, accountSession.Account.AccountNumber, accountSession.Account.Balance.ToString("0.00"));
            }
            else { throw new UnauthorizedAccessException("Invalid PIN."); }
        }

        public string GetUpdatedBalance() { return accountSession.Account.Balance.ToString("0.00"); }
    }
}
