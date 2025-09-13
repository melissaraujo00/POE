using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankAccountLibrary
{
    internal interface IBankAccount 
    {
        void MakeDeposit(decimal amount);

        void MakeWithdraw(decimal amount);

        decimal GetBalance();
    }
}
