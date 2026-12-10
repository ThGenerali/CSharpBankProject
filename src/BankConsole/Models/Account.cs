using CSharpBankProject.src.BankConsole.Data;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Security.Principal;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace CSharpBankProject.src.BankConsole.Models
{
    internal class Account
    {
        JsonAccountRepository accountRepository = new JsonAccountRepository();
        [JsonPropertyName("Id")]
        public Guid Id { get; set; }
        [JsonPropertyName("Account")]
        public int AccountNumber { get; init; }
        [JsonPropertyName("Balance")]
        public decimal Balance { get;  set; }
        [JsonPropertyName("PIN")]
        public int Pin { get; set; }

        public Account(Guid Id, int accountNumber, decimal balance, int pin)
        { 
            this.Id = Id;
            this.AccountNumber = accountNumber;
            this.Balance = balance;
            this.Pin = pin;
        }

        public void Deposit(decimal amount)
        {
            this.Balance += amount;
            accountRepository.UpdateAccount(Id, "Balance", updatedBalance: Balance);
            Console.WriteLine($"Deposit of {amount} successful. New balance: {Balance.ToString("0.00")}");
            Thread.Sleep(2000); // Wait for 2 seconds before returning to the main menu
        }

        public void Withdraw (decimal amount)
        {
            this.Balance -= amount;
            accountRepository.UpdateAccount(Id, "Balance", updatedBalance: Balance);
            Console.WriteLine($"Withdrawal of {amount} successful. New balance: {Balance.ToString("0.00")}");
            Thread.Sleep(2000); // Wait for 2 seconds before returning to the main menu
        }

        public void UpdatePin(int newPin, Account account)
        {
            this.Pin = newPin;
            accountRepository.UpdateAccount(Id, "PIN", updatedPin: Pin);
            Thread.Sleep(2000); // Wait for 2 seconds before returning to the main menu
        }

    }
}
