namespace CalcApp
{
    public partial class Form1 : Form
    {

        double firstNum, secondNum, secondNumEx, sumNum, MemoryNum;
        bool hasError = false;

        private void ResetIfError()
        {
            if (hasError)
            {
                label1.Text = "0";
                label2.Text = "";
                firstNum = 0;
                secondNum = 0;
                hasError = false;
            }
        }

        public Form1()
        {
            InitializeComponent();
            label1.Text = "0";
            comboBox1.SelectedIndex = 0;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button0_Click(object sender, EventArgs e)
        {
            if (label1.Text == "0")
            {
                label1.Text = this.button0.Text;
            }
            else
            {
                label1.Text += this.button0.Text;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (label1.Text == "0")
            {
                label1.Text = this.button1.Text;
            }
            else
            {
                label1.Text += this.button1.Text;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (label1.Text == "0")
            {
                label1.Text = this.button2.Text;
            }
            else
            {
                label1.Text += this.button2.Text;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (label1.Text == "0")
            {
                label1.Text = this.button3.Text;
            }
            else
            {
                label1.Text += this.button3.Text;
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (label1.Text == "0")
            {
                label1.Text = this.button4.Text;
            }
            else
            {
                label1.Text += this.button4.Text;
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (label1.Text == "0")
            {
                label1.Text = this.button5.Text;
            }
            else
            {
                label1.Text += this.button5.Text;
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (label1.Text == "0")
            {
                label1.Text = this.button6.Text;
            }
            else
            {
                label1.Text += this.button6.Text;
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            if (label1.Text == "0")
            {
                label1.Text = this.button7.Text;
            }
            else
            {
                label1.Text += this.button7.Text;
            }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            if (label1.Text == "0")
            {
                label1.Text = this.button8.Text;
            }
            else
            {
                label1.Text += this.button8.Text;
            }
        }

        private void button9_Click(object sender, EventArgs e)
        {
            if (label1.Text == "0")
            {
                label1.Text = this.button9.Text;
            }
            else
            {
                label1.Text += this.button9.Text;
            }
        }

        private void buttonEquals_Click(object sender, EventArgs e)
        {
            if (hasError)
            {
                ResetIfError();
                return;
            }

            if (label1.Text != "")
            {
                if (!double.TryParse(label1.Text, out secondNum))
                {
                    return;
                }
            }
            else
            {
                secondNum = 0;
            }

            if (label2.Text.Contains('+'))
            {
                if (label2.Text.Contains('='))
                {
                    label2.Text = Convert.ToString(secondNum) + " + " + Convert.ToString(secondNumEx) + " = ";
                    label1.Text = Convert.ToString(secondNum + secondNumEx);
                }
                else
                {
                    sumNum = firstNum + secondNum;
                    secondNumEx = secondNum;
                    label2.Text = Convert.ToString(firstNum) + " + " + Convert.ToString(secondNum) + " = ";
                    label1.Text = Convert.ToString(sumNum);
                }
            }
            else if (label2.Text.Contains('-'))
            {
                if (label2.Text.Contains('='))
                {
                    label2.Text = Convert.ToString(secondNum) + " - " + Convert.ToString(secondNumEx) + " = ";
                    label1.Text = Convert.ToString(secondNum - secondNumEx);
                }
                else
                {
                    sumNum = firstNum - secondNum;
                    secondNumEx = secondNum;
                    label2.Text = Convert.ToString(firstNum) + " - " + Convert.ToString(secondNum) + " = ";
                    label1.Text = Convert.ToString(sumNum);
                }
            }
            else if (label2.Text.Contains('*'))
            {
                if (label2.Text.Contains('='))
                {
                    label2.Text = Convert.ToString(secondNum) + " * " + Convert.ToString(secondNumEx) + " = ";
                    label1.Text = Convert.ToString(secondNum * secondNumEx);
                }
                else
                {
                    sumNum = firstNum * secondNum;
                    secondNumEx = secondNum;
                    label2.Text = Convert.ToString(firstNum) + " * " + Convert.ToString(secondNum) + " = ";
                    label1.Text = Convert.ToString(sumNum);
                }
            }
            else if (label2.Text.Contains('/'))
            {
                if (secondNum == 0)
                {
                    label1.Text = "На ноль делить нельзя";
                    label2.Text = firstNum + " / " + secondNum;
                    hasError = true;
                    return;
                }

                if (label2.Text.Contains('='))
                {
                    label2.Text = secondNum + " / " + secondNumEx + " = ";
                    label1.Text = (secondNum / secondNumEx).ToString();
                }
                else
                {
                    sumNum = firstNum / secondNum;
                    secondNumEx = secondNum;
                    label2.Text = firstNum + " / " + secondNum + " = ";
                    label1.Text = sumNum.ToString();
                }
            }
        }

        private void buttonPlus_Click(object sender, EventArgs e)
        {
            ResetIfError();

            if (double.TryParse(label1.Text, out firstNum))
            {
                label2.Text = label1.Text + "+";
                label1.Text = "";
            }
        }

        private void buttonMinus_Click(object sender, EventArgs e)
        {
            ResetIfError();

            if (double.TryParse(label1.Text, out firstNum))
            {
                label2.Text = label1.Text + "-";
                label1.Text = "";
            }
        }

        private void buttonMultiply_Click(object sender, EventArgs e)
        {
            ResetIfError();

            if (double.TryParse(label1.Text, out firstNum))
                {
                label2.Text = label1.Text + "*";
                label1.Text = "";
            }
        }

        private void buttonDivide_Click(object sender, EventArgs e)
        {
            ResetIfError();

            if (double.TryParse(label1.Text, out firstNum))
                {label2.Text = label1.Text + "/";
                label1.Text = "";
            }
        }

        private void buttonDot_Click(object sender, EventArgs e)
        {
            if (!(label1.Text.Contains(',')))
            {
                label1.Text += this.buttonDot.Text;
            }

        }

        private void buttonClear_Click(object sender, EventArgs e)
        {
            label1.Text = "0";
            label2.Text = "";
            firstNum = 0;
            secondNum = 0;
            hasError = false;
        }

        private void buttonMSave_Click(object sender, EventArgs e)
        {
            if (double.TryParse(label1.Text, out MemoryNum))
            {
            }
        }

        private void buttonMRead_Click(object sender, EventArgs e)
        {
            if ((label1.Text == "+") || (label1.Text == "-") || (label1.Text == "*") || (label1.Text == "/"))
            {
                label1.Text += Convert.ToString(MemoryNum);
            }
            else
            {
                label1.Text = Convert.ToString(MemoryNum);
            }
        }

        private void buttonMClear_Click(object sender, EventArgs e)
        {
            MemoryNum = 0;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex == 0)
            {
                this.BackColor = Color.Gainsboro;

                foreach (Control control in this.Controls)
                {
                    control.BackColor = Color.White;
                    control.ForeColor = Color.Black;
                }
            }
            else if (comboBox1.SelectedIndex == 1)
            {
                this.BackColor = Color.FromArgb(30, 30, 30);

                foreach (Control control in this.Controls)
                {
                    control.BackColor = Color.FromArgb(50, 50, 50);
                    control.ForeColor = Color.White;
                }
            }
        }
    }
}
