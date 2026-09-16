using CSharpBankProject.src.BankConsole.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpBankProject.src.BankConsole.Data
{
    //The JsonAccountRepository class is responsible for managing the accounts in the banking application using a JSON file as the data storage. It implements the IAccountRepository interface, which defines the methods for accessing and manipulating account data.
    internal class JsonAccountRepository : IAccountRepository
    {
        //dependency injection of the FileStream class to handle file operations for the BankDB.json file
        FileStream dB = new FileStream("BankDB.json", FileMode.OpenOrCreate, FileAccess.ReadWrite);
        public JsonAccountRepository() { }

        public Account GetAccountByUserID(Guid userId)
        {
            throw new NotImplementedException();
        }

        public void AddAccount(Guid Id, Account account)
        {
            throw new NotImplementedException();
        }

        public void DeleteAccount(Guid Id)
        {
            throw new NotImplementedException();
        }

        public void UpdateAccount(Guid Id, Account account)
        {
            throw new NotImplementedException();
        }


    }
}
