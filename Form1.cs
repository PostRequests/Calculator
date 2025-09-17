namespace Calculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            tBox.Select(tBox.Text.Length, 0);
            tBox.SelectionLength = 0;
        }

        private void button2_Click(object sender, EventArgs e)
        {
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void num_Click(object sender, EventArgs e)
        {
            Button? b = sender as Button;
        }
    }
}
