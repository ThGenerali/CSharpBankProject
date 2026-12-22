using CSharpBankProject.src.BankConsole.Interfaces;
using CSharpBankProject.src.BankConsole.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace CSharpBankProject.src.BankConsole.Data
{
    //The JsonAccountRepository class is responsible for managing the accounts in the banking application using a JSON file as the data storage. It implements the IAccountRepository interface, which defines the methods for accessing and manipulating account data.
    internal class JsonAccountRepository : IAccountRepository
    {
        private const string jsonFilePath = "../../../src/BankConsole/Data/DBprototype/Account.json";
        
        JsonSerializerOptions options = new JsonSerializerOptions
        {
            WriteIndented = true,
        };
        //The GetOwnAccount method retrieves an account from the JSON file based on the provided account Id. It parses the JSON data, searches for the account with the matching Id, and returns the corresponding Account object if found; otherwise, it returns null.
        public Account? GetOwnAccount(Guid Id)
        {
            string json = File.ReadAllText(jsonFilePath);
            if (string.IsNullOrWhiteSpace(json))
            {
                return null;
            }
            else
            {
                using JsonDocument document = JsonDocument.Parse(json);
                JsonElement root = document.RootElement;


                foreach (JsonElement account in root.EnumerateArray().GetEnumerator())
                {
                        if (account.GetProperty("Id").GetGuid() == Id)
                        {
                            return JsonSerializer.Deserialize<Account>(account);
                        }
                }
                return null;
            }
                
                
        }

        //The GetTargetAccount method retrieves an account from the JSON file based on the provided account number. It parses the JSON data, searches for the account with the matching account number, and returns the corresponding Account object if found; otherwise, it returns null.
        public Account? GetTargetAccount(int AccountNumber)
        {
            string json = File.ReadAllText(jsonFilePath);
            if (string.IsNullOrEmpty(json))
            {
                return null;
            }
            else
            {
                using JsonDocument document = JsonDocument.Parse(json);
                JsonElement root = document.RootElement;

                foreach (JsonElement account in root.EnumerateArray().GetEnumerator())
                {
                    if (account.GetProperty("Account").GetInt32() == AccountNumber)
                    {
                        // Deserialize the JSON element into an Account object that matches the provided account number.
                        return JsonSerializer.Deserialize<Account>(account); ;
                    }
                }
                return null;
            }
        }

        //The AddAccount method serializes the provided Account object into JSON format and appends it to the JSON file specified by jsonFIlePath. This allows for adding new accounts to the data storage.
        public void AddAccount(Account account)
        {
            string json = File.ReadAllText(jsonFilePath);
            string newAccount = JsonSerializer.Serialize(account, options);

            // If the file has no content starts adding the opening bracket, then the content, and the the closing bracket 
            if (string.IsNullOrWhiteSpace(json))
            {
                json = '[' + Environment.NewLine + newAccount + Environment.NewLine + ']';
                
            }
            //If the file just has the brackets starts removing the closing bracket, then adding the content, and then closing it
            else if (json.TrimEnd(']').TrimEnd() == "[")
            {
                json = json.TrimEnd(']').TrimEnd() + Environment.NewLine + newAccount + Environment.NewLine + ']';
            }
            //If the file already has content starts replacing the closing bracket to a comma, then adding the content, and then closing it
            else
            {
                json = json.TrimEnd(']').TrimEnd() + ',' + Environment.NewLine + newAccount + Environment.NewLine + ']';
            }
   
                File.WriteAllText(jsonFilePath,json);
            
        }

        //The update account have to get a json property by Id, then update the account with the new values, and finally write the updated JSON back to the file.
        public void UpdateAccount(Guid Id, string updateType, decimal updatedBalance = default, int updatedPin = default)
        {
            string json = File.ReadAllText(jsonFilePath);
            using JsonDocument document = JsonDocument.Parse(json);
            JsonElement Accounts = document.RootElement;

            foreach(JsonElement accountElement in Accounts.EnumerateArray().GetEnumerator())
            {
                if (accountElement.GetProperty("Id").GetGuid() == Id)
                {
                    Account OldAccount = JsonSerializer.Deserialize<Account>(accountElement); // Deserialize the JSON element into an Account object that matches the provided Id.
                    switch (updateType)
                    {
                        case "Balance": // Update the account properties with the new values
                            OldAccount.Balance = updatedBalance;
                            break;

                        case "PIN": // Update the account properties with the new values
                            OldAccount.Pin = updatedPin;
                            break;

                        default:
                            break;
                    } 

                    // Serialize the updated account back to JSON
                    string updatedAccount = JsonSerializer.Serialize(OldAccount, options);
                    //Replace the old account in the JSON file with the updated account
                    string updatedJson = json.Replace(accountElement.GetRawText(), updatedAccount);
                    File.WriteAllText(jsonFilePath, updatedJson); // Write the updated JSON back to the file.
                }
            }
        }


    }
}
