using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_Session06_OOP.Third_Project
{
    internal class BuyOneGetOneDiscount : Discount
    {
        public BuyOneGetOneDiscount() {
            Name = "Buy One Get One Free";
        }
        public override decimal CalculateDiscount(decimal price, int quantity)
        {
            if (quantity > 1)
                return (price / 2) * (quantity / 2);
            else
                return 0;

        }
    }
}
