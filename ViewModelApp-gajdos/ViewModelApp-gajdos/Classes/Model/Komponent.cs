using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ViewModelApp_gajdos.Classes.Model
{
    public class Komponent
    {
        public string Nazev { get; set; }
        public int Cena { get; set; }

        public Komponent(string Nazev, int Cena) 
        {
            this.Nazev = Nazev;
            this.Cena = Cena;
        }

        //Metodu to string
    }
}
