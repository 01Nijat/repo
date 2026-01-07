using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace weapon
{
   public class Ak47:Gun
    {
        public Ak47(int ammo) :base(ammo,30)
        {
                
        }
        public void autoshot()
        {
            while(true)
            {

                if (Magazine <= 0)
                {
                    Console.WriteLine("Reload edin mermi bitib! Reload etmek isteyirsizse 'r' herfi secin.");
                    string relo = Console.ReadLine().ToLower();
                    if (relo != "r")
                    {
                        Console.WriteLine("Cixis edildi");
                        break;
                    }
                    Reload();
                }
                Console.WriteLine( "Avtomatik ates ucun 'y' herfini secin, eks halda enter basin");
                string qebul = Console.ReadLine().ToLower();
                if (qebul!="y")
                {
                    Console.WriteLine("Bitdi");
                    break;
                }
                Magazine -= 10;
                Console.WriteLine($"Ates acildi mermi sayi {Magazine}");
            }
        }
        
    }
    
}
