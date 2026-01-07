namespace C_methods
{
    internal class Program
    {
        static void Main(string[] args)
        {   


            //1  return method ededlerin cut ededlerin cemi parametr bul eden
            Console.WriteLine(CutEdedCem(10));
            // 2 void method parametr qebul eden cut ededlerin cemi
            CutEded(8);
            // daha professional void methodu cut ededlerin cemi
            int netice;
            Cem(6, out netice);
            Console.WriteLine(netice);
            //tek ededler voidle obyekt yaradaraq static olmayan metod.
            Program p= new Program();
            int reqem;
            p.Tek(9, out reqem);
            Console.WriteLine(reqem);

        }

        #region
        //Bir int parametr qəbul edən və o ədədə qədər bütün cüt ədədlərin cəmini ekrana yazdıran,
        //həm return type-ı olan bir method həm də void bir method yazırsız
        public static int CutEdedCem(int a)
        {
            int suma = 0;
            for (int i = 0; i < a; i++)
            {
                if (i % 2 == 0)
                {
                    suma += i;
                }
            }
            return suma;
        }
        public static void CutEded(int a)
        {
            int suma = 0;
            for (int i = 0; i < a; i++)
            {
                if (i % 2 == 0)
                {
                    suma += i;
                }
            }
            Console.WriteLine(suma);
        }


        //daha professional void methodu, static yaziriq cunki melum mesele mainde staticdi, ve s, 
        public static void Cem(int a, out int eded)
        {
            eded = 0;
            for (int i = 0; i < a; i++)
            {
                if (i % 2 == 0)
                {
                    eded += i;
                }
            }
        }

        //static olmayan voidle tek ededlerin cemini
            public void Tek(int a, out int eded)
            {
                eded = 0;
                for (int i = 0; i < a; i++)
                {
                    if ((i % 2) == 1)
                        eded += i;
                }
            }
            #endregion    
    }
}