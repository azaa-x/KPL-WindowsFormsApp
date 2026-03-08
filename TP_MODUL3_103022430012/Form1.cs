namespace TP_MODUL3_103022430012
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button0_Click(object sender, EventArgs e)
        {
            labelOutput.Text += "0";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            labelOutput.Text += "1";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            labelOutput.Text += "2";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            labelOutput.Text += "3";
        }

        private void button4_Click(object sender, EventArgs e)
        {
            labelOutput.Text += "4";
        }

        private void button5_Click(object sender, EventArgs e)
        {
            labelOutput.Text += "5";
        }

        private void button6_Click(object sender, EventArgs e)
        {
            labelOutput.Text += "6";
        }

        private void button7_Click(object sender, EventArgs e)
        {
            labelOutput.Text += "7";
        }

        private void button8_Click(object sender, EventArgs e)
        {
            labelOutput.Text += "8";
        }

        private void button9_Click(object sender, EventArgs e)
        {
            labelOutput.Text += "9";
        }

        double angka1;
        private void buttonPlus_Click(object sender, EventArgs e)
        {
            angka1 = Convert.ToDouble(labelOutput.Text);
            labelOutput.Text = "";
        }

        private void buttonEqual_Click(object sender, EventArgs e)
        {
            double angka2 = Convert.ToDouble(labelOutput.Text);
            double hasil = angka1 + angka2;
            labelOutput.Text = hasil.ToString();
        }

        private void Kalkulator_Load(object sender, EventArgs e)
        {

        }
    }
}
