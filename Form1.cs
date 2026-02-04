using System.Linq.Expressions;
using System.Text;

namespace Assignment_4._1._2
{
    public partial class Form1 : Form
    {
        Math math = new Math();
        StringBuilder displayString = new StringBuilder();
        double firstValue;
        CalcOp? pendingOp = null;
        bool isEvaluated = false;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            displayString.Clear();
            displayString.Append(math.Result);
            RefreshTextBox();
        }

        private void RefreshTextBox()
        {
            textInput.Text = displayString.ToString();
        }

        private void Digit_Click(object sender, EventArgs e)
        {
            if (isEvaluated)
            {
                displayString.Clear();
                isEvaluated = false;
            }

            var btn = (Button)sender;

            if (displayString.Length > 0 && btn.Text != "0" && (displayString[0].Equals('0') && displayString.Length == 1))
            {
                displayString.Clear();
            }
            displayString.Append(btn.Text);
            RefreshTextBox();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            displayString.Clear();
            displayString.Append("0");
            firstValue = 0;
            pendingOp = null;
            RefreshTextBox();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (displayString.Length == 0) return;

            if (isEvaluated)
            {
                displayString.Clear();
                displayString.Append("0");
                isEvaluated = false;
                RefreshTextBox();
                return;
            }

            if (displayString.Length == 0) return;

            char last = displayString[displayString.Length - 1];

            if (last == '+' || last == '-' || last == '*' || last == '/')
            {
                pendingOp = null;
            }

            displayString.Remove(displayString.Length - 1, 1);

            if (displayString.Length == 0)
            {
                firstValue = 0;
                pendingOp = null;
                displayString.Append("0");
            }

            RefreshTextBox();
        }

        private void Op_Click(object sender, EventArgs e)
        {
            if (pendingOp != null)
            {
                Evaluate();
            }

            isEvaluated = false;

            var btn = (Button)sender;

            if (displayString.Length == 0) return;

            double current = double.Parse(displayString.ToString());

            firstValue = current;

            displayString.Append(btn.Text);

            RefreshTextBox();

            switch (btn.Text)
            {
                case "+":
                    pendingOp = CalcOp.Add;
                    break;
                case "-":
                    pendingOp = CalcOp.Subtract;
                    break;
                case "*":
                    pendingOp = CalcOp.Multiply;
                    break;
                case "/":
                    pendingOp = CalcOp.Divide;
                    break;
                default:
                    MessageBox.Show("Wrong operation!");
                    return;
            }
        }

        private void btnEvaluate_Click(object sender, EventArgs e)
        {
            Evaluate();
        }

        private void Evaluate()
        {
            if (pendingOp == null) return;

            string s = displayString.ToString();
            double result = 0, secondValue;

            switch (pendingOp)
            {
                case CalcOp.Add:
                    s = s.Substring(s.IndexOf('+') + 1);
                    if (!double.TryParse(s, out secondValue))
                    {
                        displayString.Remove(displayString.Length - 1, 1);
                        return;
                    }
                    result = math.Add(firstValue, secondValue);
                    break;
                case CalcOp.Subtract:
                    if (s[0] == '-')
                    {
                        s = s.Substring(1);
                    }
                    s = s.Substring(s.IndexOf('-') + 1);
                    if (!double.TryParse(s, out secondValue))
                    {
                        displayString.Remove(displayString.Length - 1, 1);
                        return;
                    }
                    result = math.Subtract(firstValue, secondValue);
                    break;
                case CalcOp.Multiply:
                    s = s.Substring(s.IndexOf('*') + 1);
                    if (!double.TryParse(s, out secondValue))
                    {
                        displayString.Remove(displayString.Length - 1, 1);
                        return;
                    }
                    result = math.Multiply(firstValue, secondValue);
                    break;
                case CalcOp.Divide:
                    s = s.Substring(s.IndexOf('/') + 1);
                    if (!double.TryParse(s, out secondValue))
                    {
                        displayString.Remove(displayString.Length - 1, 1);
                        return;
                    }
                    result = math.Divide(firstValue, secondValue);
                    break;
                default:
                    return;
            }

            firstValue = result;
            pendingOp = null;

            displayString.Append("=");
            displayString.Append(result.ToString());

            RefreshTextBox();

            displayString.Clear();
            displayString.Append(result.ToString());

            isEvaluated = true;
        }

        private void btnPercentage_Click(object sender, EventArgs e)
        {
            double current = double.Parse(displayString.ToString());

            displayString.Clear();
            displayString.Append(math.Percentage(current));

            RefreshTextBox();
        }

        private void btnPoint_Click(object sender, EventArgs e)
        {
            displayString.Append(".");

            RefreshTextBox();
        }

        private void btnChangeSign_Click(object sender, EventArgs e)
        {
            string full = displayString.ToString();

            if (pendingOp == null || full.IndexOfAny(new[] { '+', '-', '*', '/' }) < 0)
            {
                if (!double.TryParse(full, out double v)) return;

                v = -v;
                displayString.Clear();
                displayString.Append(v);
                RefreshTextBox();
                return;
            }

            int opIndex = full.LastIndexOfAny(new[] { '+', '-', '*', '/' });
            if (opIndex < 0) return;

            int secondStart = opIndex + 1;
            string secondPart = full.Substring(secondStart);

            if (secondPart.Length == 0) return;

            if (!double.TryParse(secondPart, out double second)) return;

            displayString.Remove(secondStart, displayString.Length - secondStart);

            second = -second;
            displayString.Append(second);

            RefreshTextBox();
        }
    }
}
