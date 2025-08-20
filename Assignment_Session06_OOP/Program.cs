using Assignment_Session06_OOP.First_Project;
using Assignment_Session06_OOP.Second_Project;
using Assignment_Session06_OOP.Third_Project;
using System.Diagnostics.Metrics;
using System.Drawing;
using System.Xml.Linq;

namespace Assignment_Session06_OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("------------------------------This IS OOP Assignment 06 !!! --------------------");
            Console.WriteLine("------------ First Project ------------------------");

            #region First Project

            #region 1.	Define 3D Point Class and the basic Constructors (use chaining in constructors).

            _3DPoint P1 = new _3DPoint(10, 20, 30);
            _3DPoint P2 = new _3DPoint(10, 20, 30);

            #endregion

            #region 2.	Override the ToString Function
            //to produce this output:
            //Point3D P = new Point3D(10, 10, 10);
            //Console.WriteLine(P.ToString());
            //Output: “Point Coordinates: (10, 10, 10)”.

            Console.WriteLine(P1.ToString());

            #endregion

            #region 3.	Read from the User the Coordinates for 2 points P1, P2 (Check the input using try Pares, Parse, Convert).

            Console.WriteLine("Enter coordinates for Point 1 (X Y Z):");
            _3DPoint P1Input = new _3DPoint();
            string[] inputP1 = Console.ReadLine().Split(' ');

            if (inputP1.Length == 3 &&
                int.TryParse(inputP1[0], out int x1) &&
                int.TryParse(inputP1[1], out int y1) &&
                int.TryParse(inputP1[2], out int z1))
            {
                P1Input.X = x1;
                P1Input.Y = y1;
                P1Input.Z = z1;
            }
            else
                Console.WriteLine("Invalid input for Point 1!");

           
            Console.WriteLine("Enter coordinates for Point 2 (X Y Z):");
            _3DPoint P2Input = new _3DPoint();
            string[] inputP2 = Console.ReadLine().Split(' ');

            try
            {
                P2Input.X = int.Parse(inputP2[0]);
                P2Input.Y = int.Parse(inputP2[1]);
                P2Input.Z = int.Parse(inputP2[2]);
            }
            catch
            {
                Console.WriteLine("Invalid input for Point 2!");
            }

            // --- Point 3 using Convert ---
            Console.WriteLine("Enter coordinates for Point 3 (X Y Z):");
            _3DPoint P3Input = new _3DPoint();
            string[] inputP3 = Console.ReadLine().Split(' ');

            try
            {
                P3Input.X = Convert.ToInt32(inputP3[0]);
                P3Input.Y = Convert.ToInt32(inputP3[1]);
                P3Input.Z = Convert.ToInt32(inputP3[2]);
            }
            catch
            {
                Console.WriteLine("Invalid input for Point 3!");
            }
            #endregion

            #region 4.	Try to use  "==" ,  If(P1 == P2)   Does it work properly? 

            if (P1 == P2)
            {
                Console.WriteLine("P1 and P2 are equal.");
            }
            else
            {
                Console.WriteLine("P1 and P2 are not equal.");
            }
            // The == operator is overloaded in the _3DPoint class, so it works properly.
            // bec I implement the operator == and operator != methods.

            #endregion

            #region 5.	Define an array of points and sort this array based on X & Y coordinates.

            _3DPoint[] points = new _3DPoint[]
            {
                new _3DPoint(5, 10, 15),
                new _3DPoint(1, 2, 3),
                new _3DPoint(10, 5, 0),
                new _3DPoint(2, 8, 6)
            };

            _3DPoint[] sortedPoints = _3DPoint.SortPoints(points);
            Console.WriteLine("Sorted Points:");
            foreach (var point in sortedPoints)
            {
                Console.WriteLine(point.ToString());
            }

            #endregion

            #region 6.	Implement ICloneable interface to be able to clone the object.

            // Cloning P1 using ICloneable interface
            Console.WriteLine("Before Cloning");
            Console.WriteLine(P2Input.ToString());
            Console.WriteLine(P3Input.ToString());
           
            Console.WriteLine("After Cloning");
            P2Input = (_3DPoint)P3Input.Clone();
            Console.WriteLine(P2Input.ToString());
            Console.WriteLine(P3Input.ToString());



            #endregion

            #endregion

            Console.WriteLine("------------------------------Second Project --------------------");
            Console.WriteLine("------------ Maths Class ------------------------");

            #region Second Project

            #region Define Class Maths that has four methods:
            //●	Add()
            //●	Subtract()
            //●	Multiply()
            //●	Divide()
            //Each of them takes two parameters. Call each method in Main().
            //NOTE : Modify the program so that you do not have to create an instance of class to call the four methods.

            Console.WriteLine("Enter first number for Maths operations:");
            decimal num1 = Convert.ToDecimal(Console.ReadLine());

            Console.WriteLine("Enter second number for Maths operations:");
            decimal num2 = Convert.ToDecimal(Console.ReadLine());

            
            decimal result = Maths.Add(num1, num2);
            Console.WriteLine($"the Addition of {num1} and {num2} = {result}");

            decimal result02 = Maths.Subtract(num1, num2);
            Console.WriteLine($"the subtraction of {num1} and {num2} = {result02}");

            decimal result03 = Maths.Multiply(num1, num2);
            Console.WriteLine($"the Multiplication of {num1} and {num2} = {result03}");

            decimal result04 = Maths.Divide(num1, num2);
            Console.WriteLine($"the Divition of {num1} and {num2} = {result04}");

            #endregion

            #endregion

            #region Third Project

            #region Part01 : Abstract Discount Class

            #region Create an abstract class Discount with:
            //o	An abstract method CalculateDiscount(decimal price, int quantity) that returns the discount amount based on the original price and quantity.
            //o A Name property to store the type of discount.


            #endregion
            #endregion

            #region Part02 : Specific Discounts

            //Implement the following concrete discount classes:

            #region PercentageDiscount:
            //▪	Accepts a percentage (e.g., 10%).
            //▪	Formula: Discount Amount = Price×Quantity×(Percentage / 100)

            #endregion

            #region FixedDiscount:
            //▪	Accepts a fixed amount to be deducted (e.g., $50).
            //▪	Formula: Discount Amount = Flat Amount×min(Quantity, 1)

            #endregion

            #region BuyOneGetOneDiscount:
            //▪	Applies a 50% discount if the quantity is greater than 1.
            //▪	Formula: Discount Amount = (Price / 2)×(Quantity÷2)

            #endregion

            #endregion

            #region Part03 : Discount Applicability

            #region Create an abstract class User with:
            //o	A Name property to store the user name.
            //o An abstract method GetDiscount() that returns a Discount object.

            #endregion

            #region Implement the following specific user types:
            //o	RegularUser: Applies a PercentageDiscount of 5%.
            //o PremiumUser: Applies a FlatDiscount of $100.
            //o GuestUser: No discount is applied

            #endregion
            #endregion

            #region Part04 : Integration
            //o	Ask  the user to input their type (Regular, Premium, or Guest).
            //o Allows the user to input product details(price and quantity).
            //o Calculates and displays the total discount and final price after applying the appropriate discount.

            Console.WriteLine("Enter your user type (Regular, Premium, Guest):");
            string? userType = Console.ReadLine()?.Trim().ToLower();
            
            User user;
            switch (userType)
            {
                case "regular":
                    user = new RegularUser();
                    break;
                case "premium":
                    user = new PremiumUser();
                    break;
                case "guest":
                    user = new GuestUser();
                    break;
                default:
                    Console.WriteLine("Invalid user type. Defaulting to GuestUser.");
                    user = new GuestUser();
                    break;
            }
            Console.WriteLine($"Welcome {user.Name}!");
            
            Console.WriteLine("Enter product price:");
            decimal price = Convert.ToDecimal(Console.ReadLine());
            
            Console.WriteLine("Enter product quantity:");
            int quantity = Convert.ToInt32(Console.ReadLine());
            
            Discount discount = user.GetDiscount();
            decimal discountAmount = discount.CalculateDiscount(price, quantity);
            decimal finalPrice = price * quantity - discountAmount;
            
            Console.WriteLine($"Discount Type: {discount.Name}");
            Console.WriteLine($"Discount Amount: {discountAmount:C}");
            Console.WriteLine($"Final Price after discount: {finalPrice:C}");

              

            #endregion

            #endregion
        }
    }
}
