using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Text;

namespace Exercise_5
{
    internal class ATM
    {
        private int balance;
        private int pin;
        void withdrawal()
        {
            if (balance <= 2000)
            {
                Console.WriteLine("Insufficient Balance");
                Console.WriteLine("Balance should be more than or equal to 2000 for withdrawal");
                Console.WriteLine($"Your Balance is: {balance}");

            }
            else
            {
                Console.WriteLine("Enter the amount to withdraw:");
                int amount = Convert.ToInt32(Console.ReadLine());
                if (amount > balance)
                {
                    Console.WriteLine("Insufficient Balance");
                }
                else
                {
                    balance -= amount;
                    Console.WriteLine($"Withdrawal successful. New balance: {balance}");
                }

            }
        }
        void deposit()
        {
            Console.WriteLine("Enter the amount to deposit:");
            int amount = Convert.ToInt32(Console.ReadLine());
            balance += amount;
            Console.WriteLine($"Deposit successful. New balance: {balance}");
        }
        public void menu()
        {
            pin = 123;
            int choice = 0;
            Console.WriteLine("----Welcome to ATM----");
            int a = 0;
            Console.WriteLine("Enter your PIN: ");
            a = Convert.ToInt32(Console.ReadLine());
            if (a == pin)
            {
               
                do
            {
               


                    Console.WriteLine("1. Balance enquiry");
                    Console.WriteLine("2. Withdrawal money");
                    Console.WriteLine("3. Deposit money");
                    Console.WriteLine("4. Exit");
                    Console.WriteLine("Enter your Choice: ");
                    choice = Convert.ToInt32(Console.ReadLine());
                    switch (choice)
                    {
                        case 1:
                            Console.WriteLine("Balance: " + balance);
                            break;
                        case 2:
                            withdrawal();
                            break;
                        case 3:
                            deposit();
                            break;
                        default:
                            Console.WriteLine("----Exit----");
                            break;
                    }
               



            } while (choice <= 3);
            }
            else { Console.WriteLine("Invalid PIN"); }
        }
    }
}
