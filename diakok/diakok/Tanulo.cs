using System;
using System.Collections.Generic;
using System.Text;

namespace diakok
{
    internal class Tanulo
    {
        public string Nev { get; }
        public string Osztaly { get; }
        public int SzuletesiEv { get; }
        public double Atlag { get; }
        public int Hianyzasok { get; }
        public Tanulo(string sor) {
            string[] mezok =  sor.Split(';');
            Nev = mezok[0];
            Osztaly = mezok[1];
            SzuletesiEv = int.Parse(mezok[2]);
            Atlag = Convert.ToDouble(mezok[3]);  // vesszős tizedes (4,5)!
            Hianyzasok = int.Parse(mezok[4]);
        }
    }
}
