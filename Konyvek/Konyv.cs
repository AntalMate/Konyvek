using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Konyvek
{
    public class Konyv
    {
        public string cim { get; set; }
        public List<string> szerzok { get; set; }
        public Kiado kiado { get; set; }
        public int oldalszam { get; set; }
        public List<string> kategoriak { get; set; }
        public int ar { get; set; }
        public bool elkeszult { get; set; }

        [JsonIgnore]
        public string szerzokSzoveg => string.Join(", ", szerzok);
        [JsonIgnore]
        public string kategoriakSzoveg => string.Join(", ", kategoriak);

        public Konyv(string cim, List<string> szerzok,  Kiado kiado, int oldalszam,
                     List<string> kategoriak, int ar, bool elkeszult)
        {
            this.cim = cim;
            this.szerzok = szerzok;
            this.kiado = kiado;
            this.oldalszam = oldalszam;
            this.kategoriak = kategoriak;
            this.ar = ar;
            this.elkeszult = elkeszult;
        }
    }
}