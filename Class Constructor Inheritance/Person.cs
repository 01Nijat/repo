using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Class_Constructor_Inheritance
{
    public class Person
    {
       public string Name;
       public string Surname;
        public int age;
        public string company;
        public Person()
        {
            Console.WriteLine("Personal is successful");
        }
        public Person(string s)
        {
            this.Surname = s;
        }
        public string Fullname()
        {
            
            return $" {Name} {Surname} ";
        }
        public string About() 
        { 
            
            return $"{Fullname()} {age} {company}";
        }
    }
}
