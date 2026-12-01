namespace SimpleCalculator
{
    partial class form_Calc
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tBox_Num2 = new TextBox();
            tBox_Num1 = new TextBox();
            btn_Add = new Button();
            btn_Subtract = new Button();
            lbl_Output = new Label();
            btn_Multiply = new Button();
            btn_Divide = new Button();
            SuspendLayout();
            // 
            // tBox_Num2
            // 
            tBox_Num2.Location = new Point(118, 12);
            tBox_Num2.Name = "tBox_Num2";
            tBox_Num2.Size = new Size(100, 23);
            tBox_Num2.TabIndex = 0;
            // 
            // tBox_Num1
            // 
            tBox_Num1.Location = new Point(12, 12);
            tBox_Num1.Name = "tBox_Num1";
            tBox_Num1.Size = new Size(100, 23);
            tBox_Num1.TabIndex = 1;
            // 
            // btn_Add
            // 
            btn_Add.Location = new Point(224, 12);
            btn_Add.Name = "btn_Add";
            btn_Add.Size = new Size(75, 23);
            btn_Add.TabIndex = 2;
            btn_Add.Text = "Add (+)";
            btn_Add.UseVisualStyleBackColor = true;
            btn_Add.Click += btn_Add_Click;
            // 
            // btn_Subtract
            // 
            btn_Subtract.Location = new Point(305, 12);
            btn_Subtract.Name = "btn_Subtract";
            btn_Subtract.Size = new Size(75, 23);
            btn_Subtract.TabIndex = 3;
            btn_Subtract.Text = "Subtract (-)";
            btn_Subtract.UseVisualStyleBackColor = true;
            btn_Subtract.Click += btn_Subtract_Click;
            // 
            // lbl_Output
            // 
            lbl_Output.AutoSize = true;
            lbl_Output.Location = new Point(12, 48);
            lbl_Output.Name = "lbl_Output";
            lbl_Output.Size = new Size(391, 15);
            lbl_Output.TabIndex = 4;
            lbl_Output.Text = "Enter a whole number into each input and click on the desired operation.";
            // 
            // btn_Multiply
            // 
            btn_Multiply.Location = new Point(386, 12);
            btn_Multiply.Name = "btn_Multiply";
            btn_Multiply.Size = new Size(75, 23);
            btn_Multiply.TabIndex = 5;
            btn_Multiply.Text = "Multiply (*)";
            btn_Multiply.UseVisualStyleBackColor = true;
            btn_Multiply.Click += btn_Multiply_Click;
            // 
            // btn_Divide
            // 
            btn_Divide.Location = new Point(467, 12);
            btn_Divide.Name = "btn_Divide";
            btn_Divide.Size = new Size(75, 23);
            btn_Divide.TabIndex = 6;
            btn_Divide.Text = "Divide (/)";
            btn_Divide.UseVisualStyleBackColor = true;
            btn_Divide.Click += btn_Divide_Click;
            // 
            // form_Calc
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(556, 190);
            Controls.Add(btn_Divide);
            Controls.Add(btn_Multiply);
            Controls.Add(lbl_Output);
            Controls.Add(btn_Subtract);
            Controls.Add(btn_Add);
            Controls.Add(tBox_Num1);
            Controls.Add(tBox_Num2);
            Name = "form_Calc";
            Text = "SimpleCalculator";
            Load += form_Calc_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox tBox_Num2;
        private TextBox tBox_Num1;
        private Button btn_Add;
        private Button btn_Subtract;
        private Label lbl_Output;
        private Button btn_Multiply;
        private Button btn_Divide;
    }
}
