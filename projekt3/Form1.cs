namespace projekt3
{
    public partial class Form1 : Form
    {
        Drzewo drzewo = new Drzewo();
        public Form1()
        {
            InitializeComponent();
           
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
            
            int liczba = int.Parse(textBox1.Text);
            
            drzewo.Dodaj(liczba);
            textBox1.Clear();

            MessageBox.Show(
                $"Liczba elementow: {drzewo.liczbaElementow}\n"+
                $"Prawe dziecko: {drzewo.korzen.prawa?.Wartosc}\n"+
                $"Lewe dziecko: {drzewo.korzen.lewa?.Wartosc}\n"+
                $"Prawe prawe dziecko{drzewo.korzen.prawa?.prawa?.Wartosc}"
                //dodaj usuwanie!!!!
               
                );
            

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            
        }
    }
}