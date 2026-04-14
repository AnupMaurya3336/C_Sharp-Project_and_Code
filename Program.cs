using System;
using System.Linq;
using Bank_Management_System.Models;

namespace Bank_Management_System
{
    internal class Program
    {
        static void Main(string[] args)
        {
            BankManagementSystemContext context = new BankManagementSystemContext();

            while (true)
            {
                Console.WriteLine("\n--- BANK MANAGEMENT SYSTEM ---");
                Console.WriteLine("1. Create Account");
                Console.WriteLine("2. Deposit");
                Console.WriteLine("3. Withdraw");
                Console.WriteLine("4. Transfer");
                Console.WriteLine("5. Show Accounts");
                Console.WriteLine("6. Transaction History");
                Console.WriteLine("7. Search Account");
                Console.WriteLine("8. Update Username");
                Console.WriteLine("9. Exit");

                Console.Write("Enter Choice: ");
                int ch;
                if (!int.TryParse(Console.ReadLine(), out ch))
                {
                    Console.WriteLine("Invalid Input ❌");
                    continue;
                }

                switch (ch)
                {
                    case 1: CreateAccount(context); break;
                    case 2: Deposit(context); break;
                    case 3: Withdraw(context); break;
                    case 4: Transfer(context); break;
                    case 5: ShowAccounts(context); break;
                    case 6: ShowHistory(context); break;
                    case 7: Search(context); break;
                    case 8: Update(context); break;
                    case 9: return;
                    default: Console.WriteLine("Invalid Choice ❌"); break;
                }
            }
        }

        // ✅ Create Account
        static void CreateAccount(BankManagementSystemContext context)
        {
            Console.Write("Enter Username: ");
            string name = Console.ReadLine();

            Console.Write("Enter Account Number: ");
            string accNo = Console.ReadLine();

            var acc = new Account
            {
                Username = name,
                AccountNumber = accNo,
                Balance = 0
            };

            context.Accounts.Add(acc);
            context.SaveChanges();

            Console.WriteLine("Account Created ✅");
        }

        // ✅ Deposit
        static void Deposit(BankManagementSystemContext context)
        {
            Console.Write("Enter Account Id: ");
            int id = Convert.ToInt32(Console.ReadLine());

            var acc = context.Accounts.Find(id);
            if (acc == null)
            {
                Console.WriteLine("Account not found ❌");
                return;
            }

            Console.Write("Enter Amount: ");
            double amount = Convert.ToDouble(Console.ReadLine());

            if (amount <= 0)
            {
                Console.WriteLine("Invalid Amount ❌");
                return;
            }

            acc.Balance += amount;

            context.BankHistories.Add(new BankHistory
            {
                AccountId = id,
                Type = "Deposit",
                Amount = amount,
                Date = DateTime.Now
            });

            context.SaveChanges();
            Console.WriteLine("Deposit Successful ✅");
        }

        // ✅ Withdraw
        static void Withdraw(BankManagementSystemContext context)
        {
            Console.Write("Enter Account Id: ");
            int id = Convert.ToInt32(Console.ReadLine());

            var acc = context.Accounts.Find(id);
            if (acc == null)
            {
                Console.WriteLine("Account not found ❌");
                return;
            }

            Console.Write("Enter Amount: ");
            double amount = Convert.ToDouble(Console.ReadLine());

            if (amount <= 0 || acc.Balance < amount)
            {
                Console.WriteLine("Insufficient Balance ❌");
                return;
            }

            acc.Balance -= amount;

            context.BankHistories.Add(new BankHistory
            {
                AccountId = id,
                Type = "Withdraw",
                Amount = amount,
                Date = DateTime.Now
            });

            context.SaveChanges();
            Console.WriteLine("Withdraw Successful ✅");
        }

        // ✅ Transfer
        static void Transfer(BankManagementSystemContext context)
        {
            Console.Write("From Account Id: ");
            int fromId = Convert.ToInt32(Console.ReadLine());

            Console.Write("To Account Id: ");
            int toId = Convert.ToInt32(Console.ReadLine());

            Console.Write("Amount: ");
            double amount = Convert.ToDouble(Console.ReadLine());

            var fromAcc = context.Accounts.Find(fromId);
            var toAcc = context.Accounts.Find(toId);

            if (fromAcc == null || toAcc == null)
            {
                Console.WriteLine("Account not found ❌");
                return;
            }

            if (amount <= 0 || fromAcc.Balance < amount)
            {
                Console.WriteLine("Invalid Transaction ❌");
                return;
            }

            fromAcc.Balance -= amount;
            toAcc.Balance += amount;

            context.BankHistories.Add(new BankHistory
            {
                AccountId = fromId,
                Type = "Transfer Out",
                Amount = amount,
                Date = DateTime.Now
            });

            context.BankHistories.Add(new BankHistory
            {
                AccountId = toId,
                Type = "Transfer In",
                Amount = amount,
                Date = DateTime.Now
            });

            context.SaveChanges();
            Console.WriteLine("Transfer Successful ✅");
        }

        // ✅ Show Accounts
        static void ShowAccounts(BankManagementSystemContext context)
        {
            var data = context.Accounts.ToList();

            foreach (var a in data)
            {
                Console.WriteLine($"{a.Id} | {a.Username} | {a.AccountNumber} | Balance: {a.Balance}");
            }
        }

        // ✅ Transaction History
        static void ShowHistory(BankManagementSystemContext context)
        {
            Console.Write("Enter Account Id: ");
            int id = Convert.ToInt32(Console.ReadLine());

            var data = context.BankHistories
                .Where(x => x.AccountId == id)
                .ToList();

            foreach (var t in data)
            {
                Console.WriteLine($"{t.Type} | {t.Amount} | {t.Date}");
            }
        }

        // ✅ Search
        static void Search(BankManagementSystemContext context)
        {
            Console.Write("Enter Username: ");
            string name = Console.ReadLine();

            var data = context.Accounts
                .Where(x => x.Username.Contains(name))
                .ToList();

            foreach (var a in data)
            {
                Console.WriteLine($"{a.Id} | {a.Username} | Balance: {a.Balance}");
            }
        }

        // ✅ Update
        static void Update(BankManagementSystemContext context)
        {
            Console.Write("Enter Account Id: ");
            int id = Convert.ToInt32(Console.ReadLine());

            var acc = context.Accounts.Find(id);

            if (acc == null)
            {
                Console.WriteLine("Account not found ❌");
                return;
            }

            Console.Write("Enter New Username: ");
            acc.Username = Console.ReadLine();

            context.SaveChanges();
            Console.WriteLine("Updated Successfully ✅");
        }
    }
}