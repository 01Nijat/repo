using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Operator_Overloading
{
    internal class Person: IComparable
    {
        public string name { get; set; }
        public string surname { get; set; }
        public int age { get; set; }
        public Person(string n, string s, int a)
        {
            name = n;
            surname = s;
            age = a;
        }

        public int CompareTo(object obj)
        {
            return ((Person)obj).age.CompareTo(this.age);
        }
    }
}
