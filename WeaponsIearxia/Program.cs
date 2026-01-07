// See https://aka.ms/new-console-template for more information


using weapon;

Console.WriteLine("Bu Bir Silah Programidir");
Gun SilahSecim = null; // yeni bir Gun instans edirik ama null cunki switchde buna qerar verilecek hans silahdi
Console.WriteLine("Bir silah secin");
Thread.Sleep(1000);
Console.WriteLine(" 1 -- Ak47");
Console.WriteLine(" 2 -- Shotgun");
Console.WriteLine(" 3 -- Sniper");
Console.WriteLine(" 4 -- Pistol");
int secim=int.Parse(Console.ReadLine());//secimi readline ile tuturuq ))) billem hele beginerdi.
switch (secim)
{
	case 1:
        SilahSecim = new Ak47(50);// bax ammolar burda property veririk ne qeder gulle varimizdi.
        Console.WriteLine("Siz Ak47 secdiniz");
        break;
		case 2:
		SilahSecim = new Shotgun(8);
        Console.WriteLine("Siz shotgun secdiniz");
        break;
	case 3:
		SilahSecim = new Sniper(7);
        Console.WriteLine("Siz sniper secdiniz");
        break; 
	case 4:
		SilahSecim = new Pistol(10);
        Console.WriteLine("Siz pistol secdiniz");
        break;
	default:
        Console.WriteLine("Adam kimi secim ele");

        return;                   
}
Thread.Sleep(2000);
Console.WriteLine("Baslayaq");
Thread.Sleep(2000);

if (SilahSecim.Magazine<=0)
{
    
    Console.WriteLine("zehmet olmasa gozle silahiniza avtomatik mermi elave edilir");
    Thread.Sleep(2000);
    SilahSecim.Reload();
    Console.WriteLine($"Hal Hazirda mermi sayi {SilahSecim.Magazine}");
}
Thread.Sleep(2000);
Console.WriteLine("Baslayiriq");
if(SilahSecim is Ak47 ak47)//hetda burda artiq intans aldigmisa is keywordu ile silahsecim Ak47 ak47 adida verdik
{
    ak47.autoshot();
   
    
}
else if (SilahSecim is Shotgun shotgun)
{
    shotgun.singleshot();
    
}
else if(SilahSecim is Sniper sniper)
{
    sniper.singleshot();
    
}
else if(SilahSecim is Pistol pistol)
{
    pistol.singleshot();
    
}

// Bu bir silah iearxiyasiydi dahada inkisaf dile biler,  

//neyse maraqli ders idi, meqsed dll ve exe ferqi idi:)