using System.Windows.Forms.VisualStyles;

namespace SimpleCalculator
{
    public partial class form_Calc : Form
    {
        public form_Calc()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        private void btn_Add_Click(object sender, EventArgs e)
        {
            try
            {
                int num1 = int.Parse(tBox_Num1.Text);
                int num2 = int.Parse(tBox_Num2.Text);
                int result = num1 + num2;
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
                int num1 = int.Parse(tBox_Num1.Text);
                int num2 = int.Parse(tBox_Num2.Text);
                int result = num1 - num2;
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
    }
}
