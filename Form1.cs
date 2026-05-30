using System;
using System.Windows.Forms;

namespace _5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnLinear_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(txtX.Text, out double x) ||
                !double.TryParse(txtY.Text, out double y) ||
                !double.TryParse(txtZ.Text, out double z))
            {
                lblLinearResult.Text = "Ошибка ввода чисел!";
                return;
            }

            if (x < 0)
            {
                lblLinearResult.Text = "Ошибка: x не может быть отрицательным (sqrt(x))";
                return;
            }
            if (Math.Abs(x) < 1e-9)
            {
                lblLinearResult.Text = "Ошибка: деление на ноль (y/x)";
                return;
            }

            double sqrtX = Math.Sqrt(x);
            double step1 = sqrtX - Math.Pow(y, 3);
            double tanVal = Math.Tan(step1);
            double tg5 = Math.Pow(tanVal, 5);

            double expVal = Math.Exp(y / x);
            double sinVal = Math.Sin(z * z);
            double u = tg5 + expVal * sinVal;

            lblLinearResult.Text = $"u = {u:F6}";
        }

        private void btnBranch_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(txtBX.Text, out double x) ||
                !double.TryParse(txtBY.Text, out double y))
            {
                lblBranchResult.Text = "Ошибка ввода чисел!";
                return;
            }

            double fx;
            if (radioCos.Checked)
                fx = Math.Cos(x);
            else if (radioSquare.Checked)
                fx = x * x;
            else
                fx = Math.Exp(x);

            double b;
            double xy = x * y;

            if (xy < 8)
            {
                double arg = y + fx;
                b = Math.Log(Math.Abs(arg)) + 3;
            }
            else if (xy > 12)
            {
                b = Math.Cos(fx) - y;
            }
            else
            {
                double inner = fx + Math.Cos(y);
                b = Math.Sinh(inner);
            }

            lblBranchResult.Text = $"b = {b:F6}";
        }
    }
}