using CSharpBankProject.src.BankConsole.Interfaces;
using CSharpBankProject.src.BankConsole.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace CSharpBankProject.src.BankConsole.Data
{
    //The JsonAccountRepository class is responsible for managing the accounts in the banking application using a JSON file as the data storage. It implements the IAccountRepository interface, which defines the methods for accessing and manipulating account data.
    internal class JsonAccountRepository : IAccountRepository
    {
        private const string jsonFIlePath = "../../../src/BankConsole/Data/DBprototype/Account.json";
        string json = File.ReadAllText(jsonFIlePath);

        //The GetOwnAccount method retrieves an account from the JSON file based on the provided account Id. It parses the JSON data, searches for the account with the matching Id, and returns the corresponding Account object if found; otherwise, it returns null.
        public Account? GetOwnAccount(Guid Id)
        {
            if (string.IsNullOrEmpty(json))
            {
                return null;
            }
            else
            {
                using JsonDocument document = JsonDocument.Parse(json);
                JsonElement Accounts = document.RootElement.GetProperty("Account");

                foreach (JsonElement account in Accounts.EnumerateArray())
                {

                    if (account.GetProperty("Id").GetGuid() == Id)
                    {
                        Account? ownAccount = JsonSerializer.Deserialize<Account>(account.GetRawText()); // Deserialize the JSON element into an Account object that matches the provided Id.
                        return ownAccount;
                    }
                }
                return null;
            }
                
                
        }

        //The GetTargetAccount method retrieves an account from the JSON file based on the provided account number. It parses the JSON data, searches for the account with the matching account number, and returns the corresponding Account object if found; otherwise, it returns null.
        public Account? GetTargetAccount(int AccountNumber)
        { 
            if (string.IsNullOrEmpty(json))
            {
                return null;
            }
            else
            {
                using JsonDocument document = JsonDocument.Parse(json);
                JsonElement Accounts = document.RootElement.GetProperty("Account");

                foreach (JsonElement account in Accounts.EnumerateArray())
                {

                    if (account.GetProperty("Account").GetInt32() == AccountNumber)
                    {
                        Account? targetAccount = JsonSerializer.Deserialize<Account>(account.GetRawText()); // Deserialize the JSON element into an Account object that matches the provided account number.
                        return targetAccount;
                    }
                }
                return null;
            }
        }

        //The AddAccount method serializes the provided Account object into JSON format and appends it to the JSON file specified by jsonFIlePath. This allows for adding new accounts to the data storage.
        public void AddAccount(Account account)
        {
            string newAccount = JsonSerializer.Serialize(account);
            File.AppendAllTextAsync(jsonFIlePath, newAccount);// Append the serialized account to the JSON file.
        }

        //The update account have to get a json property by Id, then update the account with the new values, and finally write the updated JSON back to the file.
        public void UpdateAccount(Guid Id, Account account, string UpdateType)
        {
            using JsonDocument document = JsonDocument.Parse(json);
            JsonElement Accounts = document.RootElement.GetProperty("Accounts");

            foreach(JsonElement accountElement in Accounts.EnumerateArray())
            {
                if (accountElement.GetProperty("Id").GetGuid() == Id)
                {
                    Account OldAccount = JsonSerializer.Deserialize<Account>(accountElement.GetRawText()); // Deserialize the JSON element into an Account object that matches the provided Id.
                    if (UpdateType == "Balance")
                    {
                        // Update the account properties with the new values
                        OldAccount.Balance = account.Balance;
                    } else
                    {
                        // Update the account properties with the new values
                        OldAccount.Pin = account.Pin;
                    }

                    // Serialize the updated account back to JSON
                    string updatedAccount = JsonSerializer.Serialize(OldAccount);
                    //Replace the old account in the JSON file with the updated account
                    string updatedJson = json.Replace(accountElement.GetRawText(), updatedAccount);
                    File.WriteAllText(jsonFIlePath, updatedJson); // Write the updated JSON back to the file.
                }
            }
        }


    }
}
