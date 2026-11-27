using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace projekt3
{
    internal class Wezel
    {
       public int Wartosc;
       public Wezel lewa;
       public Wezel prawa;
       public Wezel Rodzic;

        public Wezel(int wartosc, Wezel rodzic = null)
        {
            Wartosc = wartosc;
            Rodzic = rodzic;
        }
        public override string ToString()
        {
            return Wartosc.ToString();
        }



    }
}
