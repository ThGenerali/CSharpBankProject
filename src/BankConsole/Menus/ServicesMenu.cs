using CSharpBankProject.src.BankConsole.Models;
using CSharpBankProject.src.BankConsole.Services;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;



namespace CSharpBankProject.src.BankConsole.Menus
{
    internal class ServicesMenu
    {
        TextInfo textInfo = CultureInfo.CurrentCulture.TextInfo;
        private Services.Services servicesRepository = new Services.Services();

        public void RegisterUser()
        {
            try
            {
                Console.WriteLine("Please enter your name: ");
                string name = Console.ReadLine();
                name = textInfo.ToTitleCase(name.ToLower());
                Console.Clear();
                Console.WriteLine("Please enter your surname: ");
                string surname = Console.ReadLine();
                surname = textInfo.ToTitleCase(surname.ToLower());
                Console.Clear();
                if (servicesRepository.VerifyUsername(name, surname))
                {
                    Console.WriteLine($"Are you sure you want to register with the name: {name.Trim()} {surname.Trim()}? (y/n)");
                    char confirmation = Console.ReadKey().KeyChar;
                    Console.Clear();
                    confirmation = char.ToLower(confirmation);
                    if (confirmation == 'y')
                    {
                        string username = $"{name.Trim()} {surname.Trim()}";
                        Console.WriteLine("Please enter your password: ");
                        string password = Console.ReadLine();
                        Console.Clear();
                        Console.WriteLine("Please confirm your password: ");
                        string confirmPassword = Console.ReadLine();
                        Console.Clear();
                        if (!string.IsNullOrEmpty(password) && !string.IsNullOrEmpty(confirmPassword) && servicesRepository.RegisterPassword(password, confirmPassword))
                        {
                            bool validPin = false;
                            while (!validPin)
                            {
                                Console.WriteLine("Please enter your4-digit PIN: ");
                                int pin = int.Parse(Console.ReadLine());
                                Console.Clear();
                                if (servicesRepository.VerifyPin(pin))
                                {
                                    validPin = true;
                                    servicesRepository.RegisterUser(name, username, password, pin);
                                    Console.WriteLine($"The user {username} has been registred!");
                                }
                            }
                        }
                    }
                }
                Thread.Sleep(3000);
                Console.Clear();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
                Thread.Sleep(2000);
                Console.Clear();
            }
            
        }

        public (string UserName, string Balance) LoginMenu()
        {
            try
            {
                Console.WriteLine("Please enter your name and surname:");
                string nameLogin = Console.ReadLine();
                Console.Clear();
                Console.WriteLine("Please enter your password: ");
                string password = Console.ReadLine();
                Console.WriteLine("Logging in...");
                Thread.Sleep(3000);
                Console.Clear();
                var userAccount = servicesRepository.Login(nameLogin, password);
                Console.WriteLine("Login successful.");
                Thread.Sleep(1500);
                Console.Clear();
                return userAccount;
                //} 
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
                Thread.Sleep(2000);
                Console.Clear();
                return default;
            }
        }

        public void Transaction()
        {
            Console.WriteLine(@"
1. Deposit
2. Withdraw
3. Transfer
4. Cancel Transaction
Please select a transaction type:
");
            int transactionType = int.Parse(Console.ReadKey().KeyChar.ToString());
            Console.Clear();
            switch (transactionType)
            {
                case 1:
                    try
                    {
                        Console.WriteLine("You selected Deposit.");
                        Console.WriteLine("Please enter the amount: ");
                        decimal depositAmount = Convert.ToDecimal(Console.ReadLine());
                        Console.Clear();
                        Console.WriteLine("Please enter your PIN: ");
                        int depositPin = Convert.ToInt32(Console.ReadLine());
                        Console.Clear();
                        Console.WriteLine("Processing deposit...");
                        Thread.Sleep(2000);
                        servicesRepository.Deposit(depositAmount, depositPin);
                        Thread.Sleep(2000);
                        Console.Clear();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"An error occurred: {ex.Message}");
                        Thread.Sleep(2000);
                        Console.Clear();
                    }

                    break;
                case 2:
                    try
                    {
                        Console.WriteLine("You selected Withdraw.");
                        Console.WriteLine("Please enter the amount: ");
                        decimal withdrawAmount = Convert.ToDecimal(Console.ReadLine());
                        Console.Clear();
                        Console.WriteLine("Please enter your PIN: ");
                        int withdrawPin = Convert.ToInt32(Console.ReadLine());
                        Console.Clear();
                        Console.WriteLine("Processing withdrawal...");
                        Thread.Sleep(2000);
                        servicesRepository.Withdraw(withdrawAmount, withdrawPin);
                        Thread.Sleep(2000);
                        Console.Clear();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"An error occurred: {ex.Message}");
                        Thread.Sleep(2000);
                        Console.Clear();
                    }
                    break;
                case 3:
                    try
                    {
                        Console.WriteLine("You selected Transfer.");
                        Console.WriteLine("Please enter the target account number: ");
                        int targetAccountNumber = Convert.ToInt32(Console.ReadLine());
                        Console.Clear();
                        var targetAccountName = servicesRepository.GetUserNameByAccountNumber(targetAccountNumber);
                        if (!string.IsNullOrEmpty(targetAccountName))
                        {
                            Console.WriteLine($"You are transferring to {targetAccountName}. Are you sure? (y/n)");
                            char confirmation = Console.ReadKey().KeyChar;
                            Console.Clear();
                            if (char.ToLower(confirmation) != 'y')
                            {
                                Console.WriteLine("Transfer cancelled.");
                                Thread.Sleep(2000);
                                Console.Clear();
                                break;
                            }
                            Console.WriteLine("Please enter the amount: ");
                            decimal transferAmount = Convert.ToDecimal(Console.ReadLine());
                            Console.Clear();
                            Console.WriteLine("Please enter your PIN: ");
                            int transferPin = Convert.ToInt32(Console.ReadLine());
                            Console.Clear();
                            Console.WriteLine("Processing transfer...");
                            Thread.Sleep(2000);
                            servicesRepository.Transfer(targetAccountNumber, transferAmount, transferPin);
                            Console.Clear();
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"An error occurred: {ex.Message}");
                        Thread.Sleep(2000);
                        Console.Clear();
                    }
                    
                    break;
                case 4:
                    Console.WriteLine("Transaction cancelled.");
                    Thread.Sleep(1000);
                    break;
                default:
                    Console.WriteLine("Invalid selection. Please try again.");
                    Thread.Sleep(1000);
                    Console.Clear();
                    break;
            }
        }
        public void ChangePinMenu()
        {
            try
            {
                Console.WriteLine("Please enter your current PIN: ");
                int currentPin = int.TryParse(Console.ReadLine(), out int tempCurrentPin) ? tempCurrentPin : 0;
                Console.WriteLine("Please enter your new PIN: ");
                int newPin = int.TryParse(Console.ReadLine(), out int tempNewPin) ? tempNewPin : 0;
                if (servicesRepository.VerifyPin(newPin) && servicesRepository.VerifyPin(currentPin))
                {
                    Console.WriteLine("Processing PIN change...");
                    Thread.Sleep(1000);
                    servicesRepository.UpdatePin(currentPin, newPin);
                }
                Thread.Sleep(1500);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
                Thread.Sleep(2000);
                Console.Clear();
            }
            
        }

        public void ShowAccountDetailsMenu()
        {
            try
            {
                Console.WriteLine("Please enter your PIN to view account details: ");
                int pin = int.Parse(Console.ReadLine());
                Console.Clear();
                Console.WriteLine("Retrieving account details...");
                Thread.Sleep(2000);
                Console.Clear();
                var accountDetails = servicesRepository.DisplayAccountInfo(pin);
                if (accountDetails != default) {Console.WriteLine($"Account Details:\n\nName: {accountDetails.UserName}\nAccount Number: {accountDetails.AccountNumber}\nBalance: {accountDetails.Balance}");
                }
                Console.WriteLine("\nPress any key to return to the main menu.");
                Console.ReadKey();
                Console.Clear();  
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
                Thread.Sleep(2000);
                Console.Clear();
            }
                
        }

        public string GetUpdatedBalance()
        {
            return servicesRepository.GetUpdatedBalance();
        }
    }
}
