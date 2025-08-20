using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_Session06_OOP.Third_Project
{
    internal class PremiumUser : User
    {
        public PremiumUser()
        {
            Name = "Premium User";
        }
        public override Discount GetDiscount()
        {
            FixedDiscount discount = new FixedDiscount("Premium User Discount", 0.10m);
            return discount;

        }
    }
}
