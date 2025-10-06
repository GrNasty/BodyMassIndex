using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BodyMassIndex
{
    public class BMI
    {
        public static double MethodBMI(double weight, double height)
        {
            return Math.Round(weight / Math.Pow(height, 2));
        }
    }
}
