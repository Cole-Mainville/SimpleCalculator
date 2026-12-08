using System.Windows.Forms.VisualStyles;
using System.Diagnostics;

namespace SimpleCalculator
{
    public partial class form_Calc : Form
    {
        public form_Calc()
        {
            InitializeComponent();
            string path = System.IO.Path.Combine(AppContext.BaseDirectory, "Help.txt");
            if (System.IO.File.Exists(path))
                MessageBox.Show(System.IO.File.ReadAllText(path));
            else
                MessageBox.Show("Help.txt is missing.");
        }

        private void btn_Add_Click(object sender, EventArgs e)
        {
            try
            {
                double num1 = double.Parse(tBox_Num1.Text);
                double num2 = double.Parse(tBox_Num2.Text);
                double result = num1 + num2;
                lbl_Output.Text = $"{num1.ToString()} + {num2.ToString()} = {result.ToString()}";
            }
            catch (FormatException)
            {
                lbl_Output.Text = "Please enter a whole number into each input.";
            }
        }

        private void btn_Subtract_Click(object sender, EventArgs e)
        {
            try
            {
                double num1 = double.Parse(tBox_Num1.Text);
                double num2 = double.Parse(tBox_Num2.Text);
                double result = num1 - num2;
                lbl_Output.Text = $"{num1.ToString()} - {num2.ToString()} = {result.ToString()}";
            }
            catch (FormatException)
            {
                lbl_Output.Text = "Please enter a whole number into each input.";
            }
        }

        private void form_Calc_Load(object sender, EventArgs e)
        {

        }

        private void btn_Multiply_Click(object sender, EventArgs e)
        {
            try
            {
                double num1 = double.Parse(tBox_Num1.Text);
                double num2 = double.Parse(tBox_Num2.Text);
                double result = num1 * num2;
                lbl_Output.Text = $"{num1.ToString()} * {num2.ToString()} = {result.ToString()}";
            }
            catch (FormatException)
            {
                lbl_Output.Text = "Please enter a whole number into each input.";
            }
        }

        private void btn_Divide_Click(object sender, EventArgs e)
        {
            try
            {
                double num1 = double.Parse(tBox_Num1.Text);
                double num2 = double.Parse(tBox_Num2.Text);
                double result = num1 / num2;
                if (num2 == 0)
                {
                    lbl_Output.Text = "Cannot divide by zero";
                    return;
                }
                lbl_Output.Text = $"{num1.ToString()} / {num2.ToString()} = {result.ToString()}";
            }
            catch (FormatException)
            {
                lbl_Output.Text = "Please enter a whole number into each input.";
            }
        }
    }
}
