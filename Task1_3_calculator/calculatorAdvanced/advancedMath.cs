using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace calculatorAdvanced
{
    public static class advancedMath
    {
        //Calculates the value of a raised to the power of b.
        public static double Power(int a, int b)
        {

            return System.Math.Pow(a, b);

        }

        //Calculates the square root of a given number.
        public static double SquareRoot(double a)
        {
            //Guard clause to prevent the calculation of square root of zero
            if (a < 0)
                return double.NaN;
            else
                return System.Math.Sqrt(a);

        }
    }
}
