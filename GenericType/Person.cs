using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenericType
{
    internal class Person
    { 
        public string Name { get; set; }
        public string Surname { get; set; }
        public int Age {  get; set; }
        public Person(string n,string s, int a)
        {
            Name=n; Surname=s; Age=a;
        }
    }
   
}
