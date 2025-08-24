using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace calculatorCore
{
    public static class coreMath
    {
        //Calculate and return the sum of two integers
        public static int Add(int a, int b)
        {
            return a + b;
        }

        //Calculate and return the value of subtracting an integer from another
        public static int Subtract(int a, int b)
        {
            return a - b;
        }

        //Calculate and return the product of two integers
        public static int Multiply(int a, int b)
        {
            return a * b;
        }

        //Calculate and return the value of dividing an integer with another
        public static double Divide(int a, int b)
        {
            //Guard clause to prevent division by zero
            if (b == 0)
            {
                return double.NaN;
            }
            else
            {
                return (double)a / b;
            }
        }
    }
}
