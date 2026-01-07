using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenericType
{
    internal class MyList<T>
    {
        private T[] arr;
        public MyList()
        {
            arr = new T[0];
        }
        public void Add(T str)
        {
            Array.Resize(ref arr, arr.Length+1);
            arr[arr.Length-1]= str;
        }
        public void GetAll()
        {
            foreach(var item in arr)
            {
                Console.WriteLine(item);
            }
        }
    }

}
