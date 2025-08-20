using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_Session06_OOP.Third_Project
{
    internal class NoDiscount : Discount
    {
        public NoDiscount()
        {
            Name = "No Discount";
        }
        public override decimal CalculateDiscount(decimal price, int quantity) => 0;
    }
}
