namespace KPL_Week2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        double angka1, angka2, hasil;
        string operasi;

        private void btn1_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + "1";
        }

        private void btn2_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + "2";
        }

        private void btn3_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + "3";
        }

        private void btn4_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + "4";
        }

        private void btn5_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + "5";
        }

        private void btn6_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + "6";
        }

        private void btn7_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + "7";
        }

        private void btn8_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + "8";
        }

        private void btn9_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + "9";
        }

        private void btn0_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + "0";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            operasi = "+";
            angka1 = double.Parse(textBox1.Text);
            textBox1.Clear();
        }

        private void btnMin_Click(object sender, EventArgs e)
        {
            operasi = "-";
            angka1 = double.Parse(textBox1.Text);
            textBox1.Clear();
        }

        private void btnMul_Click_1(object sender, EventArgs e)
        {
            operasi = "*";
            angka1 = double.Parse(textBox1.Text);
            textBox1.Clear();
        }

        private void btnDiv_Click(object sender, EventArgs e)
        {
            operasi = "/";
            angka1 = double.Parse(textBox1.Text);
            textBox1.Clear();
        }

        private void btnEqu_Click(object sender, EventArgs e)
        {
            angka2 = double.Parse(textBox1.Text);
            switch (operasi)
            {
                case "+":
                    hasil = angka1 + angka2;
                    textBox1.Text = hasil.ToString();
                    break;
                case "-":
                    hasil = angka1 - angka2;
                    textBox1.Text = hasil.ToString();
                    break;
                case "*":
                    hasil = angka1 * angka2;
                    textBox1.Text = hasil.ToString();
                    break;
                case "/":
                    hasil = angka1 / angka2;
                    textBox1.Text = hasil.ToString();
                    break;

            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
        }
    }
}
