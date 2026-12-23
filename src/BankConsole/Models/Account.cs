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
        }

        public void Withdraw (decimal amount)
        {
            this.Balance -= amount;
        }

        public void UpdatePin(int newPin, Account account)
        {
            this.Pin = newPin;
        }

    }
}
