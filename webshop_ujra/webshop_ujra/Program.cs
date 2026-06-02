namespace webshop_ujra
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string[]> lista = Fajlbololvas();
            Console.WriteLine($"3.feladat {lista.Count}");
            Console.WriteLine($"4.feladat {lista[lista.Count - 1][2]}");
            int teljesbevetel = 0;
            foreach (string[] mezo in lista) {
                int vegosszeg = int.Parse(mezo[4]) * int.Parse(mezo[5]);
                teljesbevetel += vegosszeg;
                if (vegosszeg > 30000) {
                    Console.WriteLine($"5.feladat:\t {mezo[2]} : {vegosszeg}");
                }
            }
            Console.WriteLine($"6.feladat: {teljesbevetel}");
            var legtobb = lista.GroupBy(x => x[3]).Distinct().MaxBy(y => y.Count());
            Console.WriteLine($"7.feladat:{legtobb.Key} {legtobb.Count()}");
            Fajlbairas(lista);
            var fizetesmod = lista.Select(m => m[6]).Distinct().Count();
            Console.WriteLine($"9.feladat: {fizetesmod}");
            
            static List<string[]> Fajlbololvas()
            {
                bool letezike = false;
                List<string[]> list = new List<string[]>();
                do
                {
                    try
                    {
                        Console.WriteLine("Adjon meg egy fájlnevet.");
                        string filename = Console.ReadLine();
                        using StreamReader sr = new StreamReader(filename);
                        sr.ReadLine();
                        while (!sr.EndOfStream)
                        {
                            list.Add(sr.ReadLine().Split(';'));
                            letezike = true;
                        }
                    }
                    catch (FileNotFoundException)
                    {
                        Console.WriteLine("Nincs ilyen fájl.");
                    }
                    catch (IOException)
                    {
                        Console.WriteLine("Hiba a beolvasasnal.");
                    }

                }
                while (!letezike);

                return list;
            }
            static void Fajlbairas(List<string[]> lista) {
                using StreamWriter sw = new StreamWriter("eredmeny.txt");
                foreach (var kategoria in lista.GroupBy(m => m[3])) {
                    sw.WriteLine($"{kategoria.Key}: {kategoria.Count()} db");
                }

            }
        }
    }
}
