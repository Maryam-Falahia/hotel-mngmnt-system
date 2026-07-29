using System;
using System.Collections.Generic;

namespace BankingSystemApp
{
    internal class Program
    {
        // Shared data storage - declared at class level (static) so that
        // EVERY function below can read and modify the same three lists
        // without needing them passed in as parameters.
        static List<string> customerNames = new List<string>();
        static List<string> accountNumbers = new List<string>();
        static List<double> balances = new List<double>();

        static void Main(string[] args)
        {
            bool exitApp = false;

            while (!exitApp)
            {
                Console.WriteLine("\n===== Welcome to Spark Bank =====");
                Console.WriteLine("1. Add New Account");
                Console.WriteLine("2. Deposit Money");
                Console.WriteLine("3. Withdraw Money");
                Console.WriteLine("4. Show Balance");
                Console.WriteLine("5. Transfer Amount");
                Console.WriteLine("6. List All Accounts");
                Console.WriteLine("7. Find the Richest Customer");
                Console.WriteLine("8. Exit");
                Console.Write("Choose an option: ");

                int choice;
                try
                {
                    choice = int.Parse(Console.ReadLine() ?? "");
                }
                catch (Exception)
                {
                    Console.WriteLine("Invalid input. Please enter a number from 1 to 8.");
                    continue; // skip the rest of this loop pass, show the menu again
                }

                switch (choice)
                {
                    case 1:
                        AddAccount();
                        break;
                    case 2:
                        DepositMoney();
                        break;
                    case 3:
                        WithdrawMoney();
                        break;
                    case 4:
                        ShowBalance();
                        break;
                    case 5:
                        TransferAmount();
                        break;
                    case 6:
                        ListAllAccounts();
                        break;
                    case 7:
                        FindRichestCustomer();
                        break;
                    case 8:
                        exitApp = true;
                        Console.WriteLine("Thank you for banking with Spark Bank. Goodbye!");
                        break;
                    default:
                        Console.WriteLine("Invalid option, please choose between 1 and 8.");
                        break;
                }
            }
        }

        // ===================== SERVICE FUNCTIONS =====================
        // Each function owns ONE service end-to-end: it asks the user for
        // whatever it needs, validates it, updates the shared lists, and
        // prints the outcome. Main never reads input or prints results
        // for these services - it only shows the menu and calls them.

        // Service 1 - Add New Account
        static void AddAccount()
        {
            Console.Write("Enter customer name: ");
            string name = Console.ReadLine() ?? "";

            Console.Write("Enter new account number: ");
            string accNumber = Console.ReadLine() ?? "";

            // Manual search - account number must not already exist
            bool exists = false;
            for (int i = 0; i < accountNumbers.Count; i++)
            {
                if (accountNumbers[i] == accNumber)
                {
                    exists = true;
                    break;
                }
            }

            if (exists)
            {
                Console.WriteLine($"Error: Account number '{accNumber}' already exists.\n");
                return;
            }

            Console.Write("Enter initial deposit amount: ");
            double initialDeposit;
            try
            {
                initialDeposit = double.Parse(Console.ReadLine() ?? "" );
            }
            catch (Exception)
            {
                Console.WriteLine("Invalid amount entered. Account not created.\n");
                return;
            }

            if (initialDeposit < 0)
            {
                Console.WriteLine("Initial deposit cannot be negative. Account not created.\n");
                return;
            }

            // Add to all three lists together, keeping them in sync
            customerNames.Add(name);
            accountNumbers.Add(accNumber);
            balances.Add(initialDeposit);

            Console.WriteLine("\nAccount created successfully!");
            Console.WriteLine($"Customer Name:  {name}");
            Console.WriteLine($"Account Number: {accNumber}");
            Console.WriteLine($"Opening Balance: {initialDeposit:F2}\n");
        }

        // Service 2 - Deposit Money
        static void DepositMoney()
        {
            Console.Write("Enter account number: ");
            string accNumber = Console.ReadLine() ?? "";

            int index = FindAccountIndex(accNumber);
            if (index == -1)
            {
                Console.WriteLine("Error: Account not found.\n");
                return;
            }

            Console.Write("Enter deposit amount: ");
            double amount;
            try
            {
                amount = double.Parse(Console.ReadLine() ?? "");
            }
            catch (Exception)
            {
                Console.WriteLine("Invalid amount entered. Deposit cancelled.\n");
                return;
            }

            if (amount <= 0)
            {
                Console.WriteLine("Deposit amount must be positive. Deposit cancelled.\n");
                return;
            }

            balances[index] += amount;

            Console.WriteLine($"\nDeposit successful! New balance for {accountNumbers[index]}: {balances[index]:F2}\n");
        }

        // Service 3 - Withdraw Money
        static void WithdrawMoney()
        {
            Console.Write("Enter account number: ");
            string accNumber = Console.ReadLine() ?? "";

            int index = FindAccountIndex(accNumber);
            if (index == -1)
            {
                Console.WriteLine("Error: Account not found.\n");
                return;
            }

            Console.Write("Enter withdrawal amount: ");
            double amount;
            try
            {
                amount = double.Parse(Console.ReadLine() ?? "");
            }
            catch (Exception)
            {
                Console.WriteLine("Invalid amount entered. Withdrawal cancelled.\n");
                return;
            }

            if (amount <= 0)
            {
                Console.WriteLine("Withdrawal amount must be positive. Withdrawal cancelled.\n");
                return;
            }

            if (amount > balances[index])
            {
                Console.WriteLine($"Error: Insufficient balance. Current balance is {balances[index]:F2}.\n");
                return;
            }

            balances[index] -= amount;

            Console.WriteLine($"\nWithdrawal successful! New balance for {accountNumbers[index]}: {balances[index]:F2}\n");
        }

        // Service 4 - Show Balance
        static void ShowBalance()
        {
            Console.Write("Enter account number: ");
            string accNumber = Console.ReadLine() ?? "";

            int index = FindAccountIndex(accNumber);
            if (index == -1)
            {
                Console.WriteLine("Error: Account not found.\n");
                return;
            }

            Console.WriteLine("\n-- Account Details --");
            Console.WriteLine($"Customer Name:  {customerNames[index]}");
            Console.WriteLine($"Account Number: {accountNumbers[index]}");
            Console.WriteLine($"Current Balance: {balances[index]:F2}\n");
        }

        // Service 5 - Transfer Amount
        static void TransferAmount()
        {
            Console.Write("Enter sender's account number: ");
            string senderAcc = Console.ReadLine() ?? "";

            Console.Write("Enter receiver's account number: ");
            string receiverAcc = Console.ReadLine() ?? "";

            int senderIndex = FindAccountIndex(senderAcc);
            if (senderIndex == -1)
            {
                Console.WriteLine("Error: Sender account not found.\n");
                return;
            }

            int receiverIndex = FindAccountIndex(receiverAcc);
            if (receiverIndex == -1)
            {
                Console.WriteLine("Error: Receiver account not found.\n");
                return;
            }

            Console.Write("Enter transfer amount: ");
            double amount;
            try
            {
                amount = double.Parse(Console.ReadLine() ?? "");
            }
            catch (Exception)
            {
                Console.WriteLine("Invalid amount entered. Transfer cancelled.\n");
                return;
            }

            if (amount <= 0)
            {
                Console.WriteLine("Transfer amount must be positive. Transfer cancelled.\n");
                return;
            }

            if (amount > balances[senderIndex])
            {
                Console.WriteLine($"Error: Insufficient balance. Sender's current balance is {balances[senderIndex]:F2}.\n");
                return;
            }

            balances[senderIndex] -= amount;
            balances[receiverIndex] += amount;

            Console.WriteLine("\nTransfer successful!");
            Console.WriteLine($"Sender ({accountNumbers[senderIndex]}) new balance:   {balances[senderIndex]:F2}");
            Console.WriteLine($"Receiver ({accountNumbers[receiverIndex]}) new balance: {balances[receiverIndex]:F2}\n");
        }

        // Custom Service 1 (Option 6) - List All Accounts
        static void ListAllAccounts()
        {
            if (customerNames.Count == 0)
            {
                Console.WriteLine("No accounts have been created yet.\n");
                return;
            }

            Console.WriteLine($"\nTotal Accounts: {customerNames.Count}");
            Console.WriteLine("-- All Accounts --");
            for (int i = 0; i < customerNames.Count; i++)
            {
                Console.WriteLine($"{customerNames[i]} | {accountNumbers[i]} | Balance: {balances[i]:F2}");
            }
            Console.WriteLine();
        }

        // Custom Service 2 (Option 7) - Find the Richest Customer
        static void FindRichestCustomer()
        {
            if (customerNames.Count == 0)
            {
                Console.WriteLine("No accounts have been created yet.\n");
                return;
            }

            int richestIndex = 0;
            for (int i = 1; i < balances.Count; i++)
            {
                if (balances[i] > balances[richestIndex])
                {
                    richestIndex = i;
                }
            }

            Console.WriteLine("\n-- Richest Customer --");
            Console.WriteLine($"Customer Name:  {customerNames[richestIndex]}");
            Console.WriteLine($"Account Number: {accountNumbers[richestIndex]}");
            Console.WriteLine($"Balance:        {balances[richestIndex]:F2}\n");
        }

        // Helper - manual search for an account's index by account number
        // Returns -1 if not found
        static int FindAccountIndex(string accNumber)
        {
            for (int i = 0; i < accountNumbers.Count; i++)
            {
                if (accountNumbers[i] == accNumber)
                {
                    return i;
                }
            }
            return -1;
        }
    }
}