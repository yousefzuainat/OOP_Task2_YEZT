using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Task2_YEZT
{
    public class BankAccount
    {
        private int balance; 

        public int BALANCE
        {
            get
            {
                return balance;
            }
        }
        public void Deposit(int x)
        {
            if (x > 0){
                balance += x;
            }
        }

        public void Withdraw(int x)
        {
            if (balance >= x )
            {
                balance -= x;
            }
            else
            {
                Console.WriteLine("Error");
            }

        }
    }
}
