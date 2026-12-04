namespace listy
{
    public partial class Form1 : Form
    {
        Wezel pierwszy = null;
        
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //  Wezel w1 = new Wezel(8);
            //  Wezel w2 = new Wezel(10);
            //  Wezel w3 = new Wezel(43);

            //  w1.nastepny = w2;
            //  w2.nastepny = w3;

            //  string wynik = "";
            //  Wezel aktualny = w1;

            //  while(aktualny != null)
            //  {
            //      wynik += aktualny.Wartosc + "->";
            //      aktualny = aktualny.nastepny;
            //  }
            //  MessageBox.Show(wynik);

            int liczba = int.Parse(textBox1.Text);
            DodajNaPoczatek(liczba);
            wyswietl();


        }
        public void DodajNaPoczatek(int wartosc)
        {
            Wezel nowy = new Wezel(wartosc);
            nowy.nastepny = pierwszy;
            pierwszy = nowy;
        }
        public void wyswietl()
        {
            string wynik = "";
            Wezel aktualny = pierwszy;

            while (aktualny != null)
            {
                wynik += aktualny.Wartosc + "-> "; 
                aktualny = aktualny.nastepny;
            }
            MessageBox.Show(wynik);
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}