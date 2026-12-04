using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace listy
{
    internal class Wezel
    {
        public Wezel pierwszy = null;
        public int Wartosc;
        public Wezel nastepny;
        public Wezel poprzedni;

        public Wezel(int wartosc)
        {
            Wartosc = wartosc;
            nastepny = null;
            poprzedni = null;
        }

        

    }
    
}
