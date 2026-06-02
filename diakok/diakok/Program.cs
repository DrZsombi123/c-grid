namespace diakok
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Tanulo> tanulok = Fajlbolvasas();
            Console.WriteLine($"3.feladat: {tanulok.Count}");
            double atlag = tanulok.Average( x => x.Atlag);
            Console.WriteLine($"4.feladat: {atlag}");
            Tanulo legjobb = tanulok.MaxBy(t => t.Atlag);
            Console.WriteLine($"5.feladat: {legjobb.Nev} ({legjobb.Atlag})");
            foreach (var osztaly in tanulok.GroupBy(x => x.Osztaly))
            Console.WriteLine($"6.feladat: {osztaly.Key} : {osztaly.Count()}");
            Fajlbairas();

        }
        static List<Tanulo> Fajlbolvasas() {
            List<Tanulo> lista = new List<Tanulo>();
            bool letezik = false;
            do
            {
                try
                {
                    Console.WriteLine("Adjon meg egy fajlnevet.");
                    string filename = Console.ReadLine();
                    using StreamReader sr = new StreamReader(filename);
                    sr.ReadLine();
                    while (!sr.EndOfStream)
                    {
                        lista.Add(new Tanulo(sr.ReadLine()));

                    }
                    letezik = true;
                }
                catch (FileNotFoundException) { Console.WriteLine("Nincs ilyen fájl."); }
                catch (IOException) { Console.WriteLine("Hiba a beolvasásnál."); }

            }
            while (!letezik);
            return lista;

        }
        static void Fajlbairas() {
            Console.WriteLine("Hány tanulót generáljak?");
            int darab = int.Parse(Console.ReadLine());
            Console.WriteLine("Milyen fájlnévbe?");
            string fajlnev = Console.ReadLine();

            Random rnd = new Random();
            string[] osztalyok = { "12.A", "12.B" };

            using (StreamWriter sw = new StreamWriter(fajlnev))
            {
                sw.WriteLine("nev;osztaly;szuletesi_ev;atlag;hianyzasok");   // fejléc először
                for (int i = 1; i <= darab; i++)
                {
                    string nev = "Tanulo " + i;
                    string osztaly = osztalyok[rnd.Next(osztalyok.Length)];
                    int ev = rnd.Next(2006, 2008);                          // 2006 vagy 2007
                    double atlag = Math.Round(rnd.NextDouble() * 3 + 2, 1); // 2,0 – 5,0
                    int hianyzas = rnd.Next(0, 101);                        // 0 – 100
                    sw.WriteLine($"{nev};{osztaly};{ev};{atlag};{hianyzas}");
                }
            }
            Console.WriteLine($"8. feladat: a(z) {fajlnev} elkészült.");
        }
    }
}
