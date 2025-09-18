using System.Data;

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




        private void num_Click(object sender, EventArgs e)
        {
            // Клавиши 0-9
            if (label1.Text.EndsWith("="))
            {
                label1.Text = "";
                tBox.Text = "0";
            }

            Button? b = sender as Button;
            tBox.Text += b.Text;
            CurrentInput c = new CurrentInput();
            c.Validator(tBox);
        }

        private void buttonC_Click(object sender, EventArgs e)
        {
            // клавиша С
            tBox.Text = "0";
            label1.Text = "";
        }

        private void button21_Click(object sender, EventArgs e)
        {
            // Клавиша -/+
            if (tBox.Text[0] == '-')
            {
                tBox.Text = tBox.Text[1..];
            }
            else
            {
                tBox.Text = '-' + tBox.Text;
            }
        }

        private void backSpace_Click(object sender, EventArgs e)
        {
            // Клавиша удалить
            if (tBox.Text.Length == 1)
            {
                tBox.Text = "0";
            }
            else
            {
                tBox.Text = tBox.Text[..^1];
                CurrentInput c = new CurrentInput();
                c.Validator(tBox);
            }

        }

        private void buttonCE_Click(object sender, EventArgs e)
        {
            // клавиша CE
            tBox.Text = "0";
        }

        private void button8_Click(object sender, EventArgs e)
        {
            // Клавиши +,-,/,*
            Button? b = sender as Button;
            char[] operators = { '+', '-', '*', '/', 'x', '÷' };
            string text = label1.Text;

            if (text.Length > 0 && operators.Contains(text[^1]))
            {
                string v = label1.Text + tBox.Text;
                v = v.Replace("x", "*").Replace(",", ".").Replace("÷", "/");
                var d = new DataTable();
                tBox.Text = d.Compute(v, "").ToString();
                label1.Text = v + "=";
            }
            if ((label1.Text == "" && b.Text != "0") || label1.Text.EndsWith("="))
            {
                string r = tBox.Text.Replace(" ", "");
                label1.Text = r + b.Text;
                tBox.Text = "0";
            }
        }

        private void button24_Click(object sender, EventArgs e)
        {
            // Клавиша =
            if (label1.Text == "" || label1.Text.EndsWith("="))
                return;
            string v = label1.Text + tBox.Text;
            v = v.Replace("x", "*").Replace(",", ".").Replace("÷", "/");
            var d = new DataTable();
            tBox.Text = d.Compute(v, "").ToString();
            label1.Text = v + "=";
        }

        private void button7_Click(object sender, EventArgs e)
        {
            // Клавиша ²√x
            double number;
            if (double.TryParse(tBox.Text, out number))
            {
                if (number >= 0)
                {
                    double result = Math.Sqrt(number);
                    tBox.Text = result.ToString();
                    label1.Text = "";
                }
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            // Клавиша 1/х
            double number;
            if (double.TryParse(tBox.Text, out number))
            {
                if (number >= 0)
                {
                    double result = 1 / number;
                    tBox.Text = result.ToString();
                    label1.Text = "";
                }
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            // Клавиша x²
            double number;
            if (double.TryParse(tBox.Text, out number))
            {
                if (number >= 0)
                {
                    double result = number * number;
                    tBox.Text = result.ToString();
                    label1.Text = "";
                }
            }
        }
    }
}
