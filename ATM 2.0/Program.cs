using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATM_2._0
{
    internal class Program
    {
        static void Main()
        {
            string correctPin = "1234";
            double balance = 5000;
            List<string> transactionHistory = new List<string>();

            int attempts = 3;
            bool accessGranted = false;

            Console.WriteLine("===== ATM SYSTEM =====");

            while (attempts > 0)
            {
                Console.Write("Enter your PIN: ");
                string pin = Console.ReadLine();

                if (pin == correctPin)
                {
                    accessGranted = true;
                    break;
                }
                else
                {
                    attempts--;
                    Console.WriteLine("Incorrect PIN. Attempts remaining: " + attempts);
                }
            }

            if (!accessGranted)
            {
                Console.WriteLine("Your card has been blocked.");
                return;
            }

            int option;

            do
            {
                Console.WriteLine("\n===== ATM MENU =====");
                Console.WriteLine("1. Check Balance");
                Console.WriteLine("2. Deposit Money");
                Console.WriteLine("3. Withdraw Money");
                Console.WriteLine("4. Transaction History");
                Console.WriteLine("5. Exit");
                Console.Write("Select an option: ");

                option = int.Parse(Console.ReadLine());

                switch (option)
                {
                    case 1:
                        Console.WriteLine($"Current Balance: ${balance}");
                        transactionHistory.Add($"Checked balance: ${balance}");
                        break;

                    case 2:
                        Console.Write("Enter amount to deposit: $");
                        double deposit = double.Parse(Console.ReadLine());

                        if (deposit > 0)
                        {
                            balance += deposit;
                            Console.WriteLine("Deposit completed successfully.");
                            transactionHistory.Add($"Deposited: ${deposit}");
                        }
                        else
                        {
                            Console.WriteLine("Invalid amount.");
                        }
                        break;

                    case 3:
                        Console.Write("Enter amount to withdraw: $");
                        double withdrawal = double.Parse(Console.ReadLine());

                        if (withdrawal > 0 && withdrawal <= balance)
                        {
                            balance -= withdrawal;
                            Console.WriteLine("Withdrawal completed successfully.");
                            transactionHistory.Add($"Withdrew: ${withdrawal}");
                        }
                        else
                        {
                            Console.WriteLine("Insufficient funds or invalid amount.");
                        }
                        break;

                    case 4:
                        Console.WriteLine("\n===== TRANSACTION HISTORY =====");

                        if (transactionHistory.Count == 0)
                        {
                            Console.WriteLine("No transactions available.");
                        }
                        else
                        {
                            foreach (string transaction in transactionHistory)
                            {
                                Console.WriteLine("- " + transaction);
                            }
                        }
                        break;

                    case 5:
                        Console.WriteLine("Thank you for using our ATM.");
                        break;

                    default:
                        Console.WriteLine("Invalid option.");
                        break;
                }

            } while (option != 5);
        }
    }
}