using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Class_Constructor_Inheritance
{
    public class Student:Person
    {
        public Student()
        {
            
        }
        public Student(string s)
        {
            Surname = s;

        }
        public Student(string n, string s, int a, string c)
        {
            this.Name = n;
            this.Surname = s;
            age = a;
            company=c;            

        }
    }
}
