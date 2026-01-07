// See https://aka.ms/new-console-template for more information
using StructStatic;
#region
//string name = "Niko";
//Console.WriteLine(name.Match(@"\d"));
//int yaw = 31;
//Console.WriteLine(yaw.Power(2));
////_______________________________
////-----------------------------
////________________________________ TekrarkelimeSay_______Extension-u
//Console.WriteLine("Bir metin yaz");
//string metin = Console.ReadLine();
//Console.WriteLine("Bu metinin icinde hansi sozun sayini cixaraq?");
//string kelme = Console.ReadLine();
//Console.WriteLine("Say Budur");
//Console.WriteLine(metin.TekrarKelmeSayi(kelme));
#endregion
//

#region  Implicit & Explicit Conversions
// Risk yoxdursa implicit, risk varsa explicit 
Celsius c = new Celsius(25);
Fahrenheit f = (Fahrenheit)c;
Console.WriteLine(f);

// explicit cast etmek lazim itki olmasin deye zennimce, meselen
//double d = 5.9;
//int i = (int)d;  burada uje i=5 olur tesevur ele 0.9 itki bas verir, buna gore
//explicit onemlidir itki olmasin deye, ama itki yoxdursa implicit isdifade ede bilerik risksiz rahat.

#endregion