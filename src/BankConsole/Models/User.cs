using CSharpBankProject.src.BankConsole.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace CSharpBankProject.src.BankConsole.Models
{
    internal class User 
    {
        [JsonPropertyName("Id")]
        public Guid Id { get; init; }
        [JsonPropertyName("Name")]
        public string Name { get; }
        [JsonPropertyName("Username")]
        public string Username { get; init; }
        [JsonPropertyName("Password")]
        public string Password { get; private set; }
        public User(Guid Id, string name, string username, string password)
        {
            this.Id = Id;
            this.Name = name;
            this.Username = username;
            this.Password = password;
        }

        

        public void UpdatePassword(string newPassword, string currentPassword)
        {
            if (UserRepository.VerifyPassword(this.Username, currentPassword))
            {
                this.Password = newPassword;
            }
        } 
    }
}
