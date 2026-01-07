using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Weapons
{
    internal class Weapon
    {
        public const int maxmagazine = 60;
        public const int  MagazineFree= 0;       
        public string Name { get; protected set; }       
        public int Magazine { get; protected set; }
        public  int CurrentAmmo { get; protected set; }
        public Weapon(string n,int m)
        {
            Name = n;
            Magazine = MagazineFree;
            CurrentAmmo = m;
        }                           
        public void Reload()
        {
            if (Magazine == maxmagazine)
            {
                Console.WriteLine("Doludu");
                return;
            }
            if (CurrentAmmo>MagazineFree)
            {
                int freespace = maxmagazine - Magazine;
                int exportTomagazine = Math.Min(CurrentAmmo, freespace);
                Magazine += exportTomagazine;
                CurrentAmmo -= exportTomagazine;
                Console.WriteLine($"Reload edildi : {Magazine} gulle var, ehtiyatda qalan gulle ise bu qederdir : {CurrentAmmo}");
                
            }
            else
            Console.WriteLine("Ehtiyyatda olan Gulle qalmayib zehmet olmasa basqa silah sec");
            return;

        }
        public void automatik()
        {
            if (Magazine<=MagazineFree)
            {
                Console.WriteLine("Gulle yoxdur.zehmet olmasa reload edin yada avtomatik reload olacag.");
                Thread.Sleep(5000);
                Console.WriteLine("Reload olur gozleyin");
                Thread.Sleep(3000);
                Reload();
               
            }
            if (Magazine>MagazineFree)
            {
                int atis = Math.Min(Magazine, 10);
                Magazine -= atis;
                Console.WriteLine($"{atis} istifade edildi maqazinde qalan gulle sayi {Magazine}");
            }
            
        }
        public void single()
        {
            if (Magazine <= MagazineFree)
            {
                Console.WriteLine("Gulle yoxdur.zehmet olmasa reload edin yada sistem ozu reload edecek.");
                Thread.Sleep(5000);
                Console.WriteLine("Reload olur gozleyin");
                Thread.Sleep(3000);
                Reload();
               
            }
            if (Magazine>MagazineFree)
            {
                int atis = Math.Min(Magazine, 1);
                Magazine -= atis;
                Console.WriteLine($"{atis} istifade edildi maqazinde qalan gulle sayi {Magazine}");
            }
            
        }
       
    }
}
