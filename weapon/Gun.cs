namespace weapon
{
    public class Gun  // bele bir library var silahlarin davranislari, burdadi, her silaha xas olan davranis oz clasinda olacaq meseln ak47.cs e bax
    {
        public int CurrentAmmo { get; protected set; } // elimizde olan mermiler
        public int MagazineCapacity { get; protected set; } //maqazinin tutumu nece mermi tutur.
        public int Magazine { get; protected set; }//maqazinimizdeki mermiler.

        public Gun(int ammo, int capacity) // parametrlerden biri currentammo digeride maqazin tutumu,
        {
                CurrentAmmo=ammo; // bunu program cs de qeyd edirik
            MagazineCapacity=capacity;// bunuda tutumdu diger silah cs lerinde base edib capasitisine ne qeder tutum olmalidi qed ederik.
        }

        public void Reload()
        {
            if (CurrentAmmo<=0 || Magazine==MagazineCapacity)
            {
                Console.WriteLine("Silahinda Mermi Problemi var diqqetnen bax ya magazin doludu, yada maqazini doldurmaga mermin yoxdur!");
                return;
            }
            int hesap = MagazineCapacity - Magazine; // hesabliyir, maqazine ne qeder bos yer var.mes, 30-10=20 bos gulle yeri
            int doldur = Math.Min(CurrentAmmo, hesap); // curentamo 30 du elimizde olan meselcun, hesapda 10 mathmin en balacani goturur
            Magazine += doldur;// doldur 20 di, maqazinde 10 ve topla 30 olur, curentamodan cixilir, cunki gulle ordan gelir,
            CurrentAmmo-=doldur;// eger curentamo meselen 6 olsaydi math min 6ni gotureciydi cunki en balacani goturur. 
        }
        public void singleshot()
        {

            while (true)// tez tez sorusmalidi pramoy cixmasin deye while dongusu lazim idi)
            {
                if (Magazine <= 0)
                {
                    Console.WriteLine("Reload edin mermi bitib! Reload etmek isteyirsizse 'r' herfi secin.");
                    string relo = Console.ReadLine().ToLower();//lazimdi cunki gulle bitende cixmasin reload etsin
                    if (relo!="r")
                    {
                        Console.WriteLine("Cixis edildi");
                        break;
                    }
                    Reload();
                }
                
                Console.WriteLine("ates ucun 'y' herfine basin! eks halda enter basin");
               string qebul = Console.ReadLine().ToLower();
                if (qebul != "y")
                {

                    Console.WriteLine("Bitdi");
                    break;
                }
                Magazine--;
                Console.WriteLine($"Ates Acildi qalan mermi {Magazine}");
            }
        }
    }
   
}