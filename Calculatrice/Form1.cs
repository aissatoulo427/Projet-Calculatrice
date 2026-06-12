namespace Calculatrice
{
    public partial class Calculatri : Form
    {
        private double firstOperand = 0;
        private double secondOperand = 0;
        private string operation = string.Empty;
        private bool isNewInput = true;
        private string currentInput = string.Empty;  // Garde la saisie actuelle du nombre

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
            SetOperation("%");
        }

        private void AppendNumber(string number)
        {
            currentInput += number;

            if (!string.IsNullOrEmpty(operation))
            {
                // Afficher: firstOperand + operation + currentInput
                displayTextBox.Text = firstOperand.ToString() + operation + currentInput;
            }
            else
            {
                // Pas d'opération encore, afficher juste le nombre
                displayTextBox.Text = currentInput;
            }
        }

        private void SetOperation(string op)
        {
            if (double.TryParse(currentInput, out firstOperand) || currentInput == "")
            {
                if (currentInput == "")
                    firstOperand = 0;

                operation = op;
                currentInput = "";
                displayTextBox.Text = firstOperand.ToString() + op;
                isNewInput = true;
            }
        }

        private void Clear()
        {
            displayTextBox.Text = "0";
            firstOperand = 0;
            secondOperand = 0;
            operation = string.Empty;
            currentInput = string.Empty;
            isNewInput = true;
        }

        private void CalculateResult()
        {
            if (!string.IsNullOrEmpty(operation) && double.TryParse(currentInput, out secondOperand))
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
                    case "%":
                        if (secondOperand != 0)
                        {
                            result = firstOperand % secondOperand;
                        }
                        else
                        {
                            MessageBox.Show("Modulo par zéro non autorisé !");
                            Clear();
                            return;
                        }
                        break;
                }

                displayTextBox.Text = result.ToString();
                currentInput = result.ToString();
                firstOperand = result;
                operation = string.Empty;
                isNewInput = true;
            }
        }

        private void AppendComma()
        {
            if (!currentInput.Contains(","))
            {
                currentInput += ",";

                if (!string.IsNullOrEmpty(operation))
                {
                    displayTextBox.Text = firstOperand.ToString() + operation + currentInput;
                }
                else
                {
                    displayTextBox.Text = currentInput;
                }
            }
        }

        private void ApplyPercentage()
        {
            // Cette fonction n'est plus utilisée
            // Le modulo est maintenant géré par SetOperation("%") et CalculateResult()
        }

        private void ToggleSign()
        {
            if (!string.IsNullOrEmpty(currentInput))
            {
                if (double.TryParse(currentInput, out double value))
                {
                    currentInput = (-value).ToString();

                    if (!string.IsNullOrEmpty(operation))
                    {
                        displayTextBox.Text = firstOperand.ToString() + operation + currentInput;
                    }
                    else
                    {
                        displayTextBox.Text = currentInput;
                    }
                }
            }
            else if (!string.IsNullOrEmpty(operation))
            {
                // Si on change le signe du premier opérande après l'opérateur
                firstOperand = -firstOperand;
                displayTextBox.Text = firstOperand.ToString() + operation;
            }
        }
    }
}
