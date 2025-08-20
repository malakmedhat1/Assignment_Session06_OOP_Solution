using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_Session06_OOP.Third_Project
{
    internal class FixedDiscount : Discount
    {
        public decimal FlatAmount { get; set; }
        public FixedDiscount(string name, decimal amount)
        {
            Name = name;
            FlatAmount = amount;
        }
        public override decimal CalculateDiscount(decimal price, int quantity)
        {
            return (FlatAmount * Math.Min(quantity,1));
        }

    }
}
