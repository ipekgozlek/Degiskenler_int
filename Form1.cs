namespace Degiskenler_int
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int kenar, alan, cevre;
            kenar = 10;
            alan = kenar * kenar;
            cevre = kenar * 4;
            label1.Text = "Karenin Alanı: " + alan + " cevre: "+ cevre;
            // öncesinde string ifade kullanınca alan ve cevreye tostring() eklemeye gerek kalmadı.
            //normalde:
            //label1.Text = alan.ToString();
        }
    }
}
