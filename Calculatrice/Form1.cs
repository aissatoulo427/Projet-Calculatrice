namespace Calculatrice
{
    public partial class Calculatri : Form
    {
        private double firstOperand = 0;
        private double secondOperand = 0;
        private string operation = string.Empty;
        private bool isNewInput = true;

        public Calculatri()
        {
            InitializeComponent();
        }

        // Gestionnaires d'événements pour les boutons
        private void button1_Click(object sender, EventArgs e)
        {
            AppendNumber("9");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            AppendNumber("8");
        }

        private void button3_Click(object sender, EventArgs e)
        {
            AppendNumber("7");
        }

        private void button4_Click(object sender, EventArgs e)
        {
            SetOperation("+");
        }

        private void button5_Click(object sender, EventArgs e)
        {
            SetOperation("-");
        }

        private void button6_Click(object sender, EventArgs e)
        {
            SetOperation("*");
        }

        private void button7_Click(object sender, EventArgs e)
        {
            SetOperation("/");
        }



        private void button8_Click(object sender, EventArgs e)
        {
            CalculateResult();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            AppendNumber("4");
        }

        private void button10_Click(object sender, EventArgs e)
        {
            AppendNumber("1");
        }

        private void button11_Click(object sender, EventArgs e)
        {
            Clear();
        }

        private void button12_Click(object sender, EventArgs e)
        {
            AppendComma();
        }

        private void button13_Click(object sender, EventArgs e)
        {
            AppendNumber("5");
        }

        private void button14_Click(object sender, EventArgs e)
        {
            AppendNumber("2");
        }

        private void button15_Click(object sender, EventArgs e)
        {
            ToggleSign();
        }

        private void button16_Click(object sender, EventArgs e)
        {
            Application.Exit();
            
        }

        private void button17_Click(object sender, EventArgs e)
        {
            AppendNumber("6");
        }

        private void button18_Click(object sender, EventArgs e)
        {
            AppendNumber("3");
        }

        private void button19_Click(object sender, EventArgs e)
        {
            AppendNumber("0");
        }

        private void button20_Click(object sender, EventArgs e)
        {
            ApplyPercentage();
           
        }

        private void AppendNumber(string number)
        {
            if (isNewInput)
            {
                displayTextBox.Text = number;
                isNewInput = false;
            }
            else
            {
                displayTextBox.Text += number;
            }
        }

        private void SetOperation(string op)
        {
            if (double.TryParse(displayTextBox.Text, out firstOperand))
            {
                operation = op;
                isNewInput = true;
            }
        }

        private void Clear()
        {
            displayTextBox.Text = "0";
            firstOperand = 0;
            secondOperand = 0;
            operation = string.Empty;
            isNewInput = true;
        }

        private void CalculateResult()
        {
            if (double.TryParse(displayTextBox.Text, out secondOperand))
            {
                double result = 0;

                switch (operation)
                {
                    case "+":
                        result = firstOperand + secondOperand;
                        break;
                    case "-":
                        result = firstOperand - secondOperand;
                        break;
                    case "*":
                        result = firstOperand * secondOperand;
                        break;
                    case "/":
                        if (secondOperand != 0)
                        {
                            result = firstOperand / secondOperand;
                        }
                        else
                        {
                            MessageBox.Show("Division par zéro non autorisée !");
                            Clear();
                            return;
                        }
                        break;
                }

                displayTextBox.Text = result.ToString();
                isNewInput = true;
            }
        }

        private void AppendComma()
        {
            if (!displayTextBox.Text.Contains(","))
            {
                displayTextBox.Text += ",";
            }
        }

        private void ApplyPercentage()
        {
            if (double.TryParse(displayTextBox.Text, out double value))
            {
                value /= 100;
                displayTextBox.Text = value.ToString();
            }
        }

        private void ToggleSign()
        {
            if (double.TryParse(displayTextBox.Text, out double value))
            {
                value = -value;
                displayTextBox.Text = value.ToString();
            }
        }
    }
}
