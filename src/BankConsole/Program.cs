using CSharpBankProject.src.BankConsole.Menus;
using System.Collections;

namespace CSharpBankProject.src.BankConsole
{
    internal class Program
    {
        private static ServicesMenu servicesMenu = new ServicesMenu();
        private static MainMenu consoleMenu = new MainMenu();
        public static void Main(string[] args)
        {
            int menuChoice = 0;
            while (menuChoice != 3)
            {
                menuChoice = consoleMenu.MainMenuI();
                Console.Clear();
                switch (menuChoice)
                {
                    case 1:
                        var loginService = servicesMenu.LoginMenu();
                        int accountMenuChoice = loginService != default ? consoleMenu.AccountMenu(loginService.UserName, loginService.Balance) : 4;
                        Console.Clear();
                        while (accountMenuChoice != 4)
                        {
                            switch (accountMenuChoice)
                            {
                                case 1:
                                    servicesMenu.Transaction();
                                    break;
                                case 2:
                                    servicesMenu.ShowAccountDetailsMenu();
                                    break;
                                case 3:
                                    servicesMenu.ChangePinMenu();
                                    Console.Clear();
                                    break;
                                case 4:
                                    Console.WriteLine("Logging out...");
                                    System.Threading.Thread.Sleep(1000);
                                    break;
                                default:
                                    Console.WriteLine("Invalid choice. Please try again.");
                                    System.Threading.Thread.Sleep(1000);
                                    break;
                            }
                            accountMenuChoice = consoleMenu.AccountMenu(loginService.UserName, servicesMenu.GetUpdatedBalance());
                            Console.Clear();
                        }
                            
                        break;
                    case 2:
                        servicesMenu.RegisterUser();
                        break;
                    case 3:
                        Console.WriteLine("See you later!");
                        System.Threading.Thread.Sleep(1000);
                        Console.Clear();
                        break;
                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        System.Threading.Thread.Sleep(1000);
                        Console.Clear();
                        break;
                }
            }
        }

    }
}
