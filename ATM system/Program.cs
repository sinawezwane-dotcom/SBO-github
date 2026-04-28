using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATM_system
{
    using System;

    class Program
    {
        static void Main()
        {
            string name;
            double balance, withdrawal, updatedBalance;

            Console.WriteLine("===== CTU SIMPLE ATM SYSTEM =====\n");

            // Name input
            Console.WriteLine("HI , WHAT IS YOUR NAME?");
            name = Console.ReadLine();

            Console.WriteLine("\nWELCOME " + name.ToUpper() + "!");

            // Balance input
            balance = GetValidAmount("Enter account balance: ");

            // Withdrawal input
            withdrawal = GetValidAmount("Enter withdrawal amount: ");

            // Process withdrawal
            if (withdrawal <= balance)
            {
                updatedBalance = balance - withdrawal;

                Console.WriteLine("\nWithdrawal successful!");
                Console.WriteLine("Updated Balance: " + updatedBalance.ToString("F2"));
            }
            else
            {
                Console.WriteLine("\nInsufficient funds!");
                updatedBalance = balance;
            }

            // Transaction time
            Console.WriteLine("Transaction Time: " + DateTime.Now.ToString("dd MMM yyyy HH:mm:ss"));

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }

        // Validation method
        static double GetValidAmount(string message)
        {
            double amount;
            bool valid;

            do
            {
                Console.Write(message);
                valid = double.TryParse(Console.ReadLine(), out amount);

                if (!valid)
                {
                    Console.WriteLine("Invalid input! Enter a numeric value.");
                }

            } while (!valid);

            return amount;
        }
    }
}


