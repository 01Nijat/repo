// See https://aka.ms/new-console-template for more information
using Weapons;

Console.WriteLine("Weapon series");
Thread.Sleep(1000);
Weapon Ak47 = new Weapon("Ak47", 100);
Console.WriteLine(Ak47.Magazine);
Console.WriteLine(Ak47.CurrentAmmo);
Console.WriteLine(Ak47.Name);
Ak47.automatik();
Ak47.single();
Ak47.Reload();
Ak47.Reload();
