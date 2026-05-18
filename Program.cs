
using System.Linq.Expressions;

namespace EvVegiArakCLI_13A_diak
{
    public class Program
    {
        public static List<Arak> araks = new List<Arak>();
        public static void Main(string[] args)
        {
            Beolvasas();

            TermekekSzama();

            Feladat4();
            Feladat5();
            Feladat6();
        }
        public static int MinSorszam(int Szeptember,int Oktober,int November,int December)
        {
            List<int> temp = new List<int>() { Szeptember, Oktober, November, December };
            return temp.IndexOf(temp.Min()) + 9;
        }
        private static void Feladat6()
        {
            StreamWriter sw = new StreamWriter("olcso.txt");
            for (int i = 0; i < araks.Count; i++)
            {
                sw.WriteLine($"{araks[i].Kod};{araks[i].Megnevezes};{araks[i].MinHonapSorszam()}");
            }
            sw.Close();
        }

        private static void Feladat5()
        {
            int szeptember = 0;
            int oktober = 0;
            int november = 0;
            int december = 0;
            foreach (var item in araks)
            {
                switch (item.MinHonapSorszam())
                {
                    case 9: szeptember++; break;
                    case 10: oktober++; break;
                    case 11: november++; break;
                    case 12: december++; break;
                }
            }
            Console.WriteLine($"A 9 hónapban {szeptember} db termék ára volt a legalacsonyabb.");
            Console.WriteLine($"A 10 hónapban {oktober} db termék ára volt a legalacsonyabb.");
            Console.WriteLine($"A 11 hónapban {november} db termék ára volt a legalacsonyabb.");
            Console.WriteLine($"A 12 hónapban {december} db termék ára volt a legalacsonyabb.");
        }

        static void Feladat4()
        {
            Console.WriteLine("4. feladat:\r\nKérem adja meg a termék kódját! ");
            int keresett = int.Parse(Console.ReadLine());
            bool vane = false;
            foreach (Arak item in araks)
            {
                if (item.Kod == keresett )
                {
                    vane = true;
                    switch (item.MinHonapSorszam())
                    {
                        case 9:
                            Console.WriteLine($"A(z) {item.Megnevezes.ToLower()} szeptember hónapban volt a legolcsóbb."); break;
                        case 10:
                            Console.WriteLine($"A(z) {item.Megnevezes.ToLower()} oktober hónapban volt a legolcsóbb.");break;
                        case 11: Console.WriteLine($"A(z) {item.Megnevezes.ToLower()} november hónapban volt a legolcsóbb."); break;
                        case 12: Console.WriteLine($"A(z) {item.Megnevezes.ToLower()} december hónapban volt a legolcsóbb."); break;
                        

                    }
                   
                    
                }
               
            }
            if (vane == false)
            {
                Console.WriteLine("Nincs ilyen termék a listában :(");
            }
        }

        public static void Beolvasas()
        {
            StreamReader sr = new StreamReader("TermekekArai.txt");
            sr.ReadLine();
            while (!sr.EndOfStream)
            {
                araks.Add(new Arak(sr.ReadLine()));
            }
            sr.Close();
        }

        static void TermekekSzama()
        {
            Console.WriteLine($"1. feladat:\r\nAz állományban {araks.Count()} db termék található.\r\n");
        }
    }
}
