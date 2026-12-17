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
