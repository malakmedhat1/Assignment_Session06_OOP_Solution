using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_Session06_OOP.Third_Project
{
    internal class GuestUser : User
    {
        public override Discount GetDiscount()
        {
            return new BuyOneGetOneDiscount();
        }
        public GuestUser()
        {
            Name = "Guest User";
        }
    }
}
