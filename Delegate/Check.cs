using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Delegate
{
    internal class Check
    {
        public delegate bool Yoxla(int n);
        public static bool Tekeded(int n)
        {
            return n % 2 != 0;
        }
        public static bool Cuteded(int n)
        {
            return n % 2 == 0;
        }

        public static int Netice(Yoxla func, params int[]arr)
        {
            int sum = 0;
            foreach (var item in arr)
            {
                if (func(item))
                {
                    sum += item;
                }
                
            }
            return sum;

        }
    }

}
