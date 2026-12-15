using CSharpBankProject.src.BankConsole.Interfaces;
using CSharpBankProject.src.BankConsole.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace CSharpBankProject.src.BankConsole.Data
{
    internal class JsonUserRepository : IUserRepository
    {
        private const string jsonFilePath = "../../../src/BankConsole/Data/DBprototype/User.json";
        string json = File.ReadAllText(jsonFilePath);
        JsonSerializerOptions options = new JsonSerializerOptions
        {
            WriteIndented = true,
        };

        // Get a user by their username and password from the JSON file
        public User? GetOwnUser(string username, string password)
        {
            if (string.IsNullOrEmpty(json))
            {
                return null;
            }
            else
            {
                using JsonDocument document = JsonDocument.Parse(json);
                JsonElement users = document.RootElement.GetProperty("User");

                foreach (JsonElement user in users.EnumerateArray())
                {
                    string storedUsername = user.GetProperty("Username").GetString() ?? string.Empty;
                    string storedPassword = user.GetProperty("Password").GetString() ?? string.Empty;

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
            using JsonDocument document = JsonDocument.Parse(json);
            JsonElement users = document.RootElement.GetProperty("User");

            foreach (JsonElement user in users.EnumerateArray())
            {
                Guid storedId = user.GetProperty("Id").GetGuid();
                if (storedId == Id)
                {
                    User? targetUser = JsonSerializer.Deserialize<User>(user.GetRawText());
                    return targetUser;
                }
            } 
            return null;
        }

        // Add a new user to the JSON file
        public void AddUser(User user)
        {
            string newUser = JsonSerializer.Serialize(user, options);
            // Remove the closing bracket.
            json = json.TrimEnd().TrimEnd(']');

            // Add a comma if the array already contains an account.
            if (json.TrimEnd() != "[")
                json += ",";

            // Append the new account and close the array.
            json += Environment.NewLine + newUser + Environment.NewLine + "]";

            File.WriteAllText(jsonFilePath, json);
        }
    }
}
