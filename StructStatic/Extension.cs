using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace StructStatic
{   
    #region
    //Extensionlar
    public static class Extension
        {
            public static bool Match(this string str, string pattern)
            {
                return Regex.IsMatch(str, pattern);

            }

           public static double Power(this int n, int pow)
           {
            return Math.Pow(n, pow);
           }
           public static int TekrarKelmeSayi(this string m, string k) 
           {
            
            return Regex.Matches(m, $@"\b{Regex.Escape(k)}\b", RegexOptions.IgnoreCase).Count;

           }

        }
    //
    #endregion
    #region
    class Celsius
    {
        public double Value { get; }

        public Celsius(double value)
        {
            Value = value;
        }

        public static explicit operator Fahrenheit(Celsius c)
        {
            return new Fahrenheit(c.Value * 9 / 5 + 32);
        }
    }

    class Fahrenheit
    {
        public double Value { get; }

        public Fahrenheit(double value)
        {
            Value = value;
        }
        public override string ToString()
        {
            return $"{Value} °F";
        }
    }

    #endregion
}
