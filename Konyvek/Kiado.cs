using System;
using System.Collections.Generic;
using System.Text;

namespace Konyvek
{
    public class Kiado
    {
        public string nev { get; set; }
        public int kiadas_ev { get; set; }
        public string orszag { get; set; }

        public Kiado(string nev, int kiadas_ev, string orszag)
        {
            this.nev = nev;
            this.kiadas_ev = kiadas_ev;
            this.orszag = orszag;
        }
        public override string ToString()
        {
            return nev + " (" + kiadas_ev + ", " + orszag + ")";
        }
    }
}
