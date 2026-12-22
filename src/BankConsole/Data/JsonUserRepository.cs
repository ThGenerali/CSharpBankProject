using CSharpBankProject.src.BankConsole.Interfaces;
using CSharpBankProject.src.BankConsole.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace CSharpBankProject.src.BankConsole.Data
{
    internal class JsonUserRepository : IUserRepository
    {
        private const string jsonFilePath = "../../../src/BankConsole/Data/DBprototype/User.json";
        
        JsonSerializerOptions options = new JsonSerializerOptions
        {
            WriteIndented = true,
        };

        // Get a user by their username and password from the JSON file
        public User? GetOwnUser(string username, string password)
        {
            string json = File.ReadAllText(jsonFilePath);
            if (string.IsNullOrWhiteSpace(json))
            {
                return null;
            }
            else
            {
                using JsonDocument document = JsonDocument.Parse(json);
                JsonElement users = document.RootElement;

                foreach (JsonElement user in users.EnumerateArray().GetEnumerator())
                {
                    string storedUsername = user.GetProperty("Username").GetString().ToLower() ?? string.Empty;
                    string storedPassword = user.GetProperty("Password").GetString() ?? string.Empty;
                    storedUsername = Regex.Replace(storedUsername, @"\s", "");
                    if (storedUsername.Trim() == username && storedPassword == password)
                    {
                        User? ownUser = JsonSerializer.Deserialize<User>(user.GetRawText());
                        return ownUser;
                    }
                }
                return null;
            }
        }

        // Get a user by their ID from the JSON file
        public User? GetTargetUser(Guid Id)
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


                foreach (JsonElement user in root.EnumerateArray().GetEnumerator())
                {
                    if (user.GetProperty("Id").GetGuid() == Id)
                    {
                        return JsonSerializer.Deserialize<User>(user);
                    }
                }
                return null;
            }
        }

        // Add a new user to the JSON file
        public void AddUser(User user)
        {
            string json = File.ReadAllText(jsonFilePath);
            string newUser = JsonSerializer.Serialize(user, options);

            // If the file has no content starts adding the opening bracket, then the content, and the the closing bracket 
            if (string.IsNullOrWhiteSpace(json))
            {
                json = '[' + Environment.NewLine + newUser + Environment.NewLine + ']';

            }
            //If the file just has the brackets starts removing the closing bracket, then adding the content, and then closing it
            else if (json.TrimEnd(']').TrimEnd() == "[")
            {
                json = json.TrimEnd(']').TrimEnd() + Environment.NewLine + newUser + Environment.NewLine + ']';
            }
            //If the file already has content starts replacing the closing bracket to a comma, then adding the content, and then closing it
            else
            {
                json = json.TrimEnd(']').TrimEnd() + ',' + Environment.NewLine + newUser + Environment.NewLine + ']';
            }

            File.WriteAllText(jsonFilePath, json);
        }
    }
}
