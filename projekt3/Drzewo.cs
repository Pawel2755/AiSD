using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace projekt3
{
    internal class Drzewo
    {
        public Wezel korzen;
        public int liczbaElementow;
        public void Dodaj(int a)
        {
            this.DodajBTS(new Wezel(a));
        }
        public void DodajBTS(Wezel nowyWezel)
        {
            if (korzen == null)
            {
                korzen = nowyWezel;
                liczbaElementow++;
                return;
            }

            Wezel obecny = korzen;

            while (true)
            {
                if (nowyWezel.Wartosc < obecny.Wartosc)
                {
                    if (obecny.lewa == null)
                    {
                        obecny.lewa = nowyWezel;
                        liczbaElementow++;
                        return;
                    }
                    obecny = obecny.lewa;
                }
                else
                {
                    if (obecny.prawa == null)
                    {
                        obecny.prawa = nowyWezel;
                        liczbaElementow++;
                        return;
                    }
                    obecny = obecny.prawa;
                }
            }
        }
        
    }
}
