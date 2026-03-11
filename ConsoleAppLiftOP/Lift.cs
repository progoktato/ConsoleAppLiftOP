using System;
using System.Collections.Generic;
using System.Diagnostics.Tracing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppLiftOP
{
    public class Lift
    {
        int aktszint;  //Hol van most?

        byte maxFo; // Mennyi fő fér be
        byte aktFo; // Hányan vannak benne?

        List<int> megallok;

        //List<string> log = new List<string>();

        // Propert (jellemző) #1
        public int AktualisSzint
        {
            get
            {
                return this.aktszint;
            }
        }

        // Propert (jellemző) #2
        public byte HanyanVannakBenne { get => this.aktFo; }

        // Propert (jellemző) #3
        public byte MaximumLetszam => this.maxFo;

        //MinSzint

        //MaxSzint

        //public List<int> Megallok { get => megallok;}
        //public List<string> Log { get => log;  }

        public Lift(byte maxfo, List<int> kapottMegallok)
        {
            this.maxFo = maxfo;
            this.aktFo = 0;
            this.aktszint = kapottMegallok[0];

            // ROSSZ! NAGYON ROSSSSSSZ!
            //this.megallok = kapottMegallok;

            megallok = new List<int>();
            foreach (var item in kapottMegallok)
            {
                megallok.Add(item);
            }

            // todo Ez maj kelleni fog!
        }

        /// <summary>
        /// Létrehoz a minden köztes szinten megálló liftet.
        /// </summary>
        /// <param name="maxfo"></param>
        /// <param name="minSzint"></param>
        /// <param name="maxSzint"></param>
        public Lift(byte maxfo, int minSzint, int maxSzint)
        {
            this.maxFo = maxfo;
            this.aktFo = 0;
            this.aktszint = minSzint;
            megallok = new List<int>();
            for (int i = minSzint; i < maxSzint + 1; i++)
            {
                megallok.Add(i);
            }
        }


        public void Menj(int hova)
        {
            if (!megallok.Contains(hova))
            {
                throw new ArgumentException("Menj: Nincs ilyen szint!");
            }
            else
            {
                aktszint = hova;
            }
        }

        //Ha többet akar beszállítani, mint mennyi befér, akkor kivétel
        public void Beszall(byte fo)
        {
            if (this.aktFo + fo > this.maxFo)
            {
                throw new ArgumentException($"Nem fér be újabb {fo} ember a liftbe!");
                //this.aktFo = this.maxFo;
            }
            else
            {
                this.aktFo += fo;
            }
        }

        /// Ha többet akar kiszállítani, mint amennyi benne van, akkor kivétel
        public void Kiszall(byte fo)
        {
            if (this.aktFo - fo < 0)
            {
                throw new ArgumentException($"Nem tud ennyi {fo} ember kiszállni a liftből!");
            }
            else
            {
                this.aktFo -= fo;
            }
        }
        public void MindKiszal()
        {
            this.aktFo = 0;
        }

        public string MegallokString()
        {
            return String.Join('-', this.megallok);
        }
    }
}
