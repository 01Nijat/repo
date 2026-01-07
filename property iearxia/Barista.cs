using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace property_iearxia
{
    public class Barista
    {
        private const int MinimumGrinderBeans = 10;
        public bool Machine { get; private set; }
        public int Grinder { get; private set; }
        

        public Barista(int amount)
        {
            
            Grinder= amount;
            Console.WriteLine($"sizin grinderinizde hal hazirda {Grinder} qr coffee vardir");
        }
        public void TurnmachineOn()
        {
            Machine = true;
            Console.WriteLine("Aparat hazirlasir");
        }
        public void AddCoffee(int amount)
        {
            Grinder += amount;
            Console.WriteLine($" {amount}  gram Coffee elave edildi.Grinderinizde {Grinder} gram coffee var!");

        }
        public void make()
        {
            if (!Machine)
            {
                Console.WriteLine("Xais edirik Aparati Qosun");
                return;
            }
            if(Grinder <=MinimumGrinderBeans) 
            {
                Console.WriteLine("   Coffeeniz Bitib! Zehmet olmasa Elave edin!   ");
                int add = int.Parse(Console.ReadLine());
                AddCoffee(add);
            }
            Grinder-=MinimumGrinderBeans;
            Console.WriteLine("Coffee Hazidir  ");
            Console.WriteLine($"  {Grinder} gram coffee qaldi" );
        }

       
    }
   

}
