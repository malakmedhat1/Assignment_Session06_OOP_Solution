using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_Session06_OOP.Third_Project
{
    internal class RegularUser : User
    {
        public RegularUser ()
        {
            Name = "Regular User";
        }
        public override Discount GetDiscount()
        {
            PercentageDiscount discount = new PercentageDiscount("Regular User Discount", 0.05m);
            return discount;
        }
    }
}
