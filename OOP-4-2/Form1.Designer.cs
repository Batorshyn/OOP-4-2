namespace OOP_4_2
{
    partial class Form1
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
            textBoxDenomination = new TextBox();
            textBoxQuantity = new TextBox();
            textBoxEuroRate = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            buttonCalculate = new Button();
            textBoxOutput = new TextBox();
            SuspendLayout();
            // 
            // textBoxDenomination
            // 
            textBoxDenomination.Location = new Point(155, 55);
            textBoxDenomination.Name = "textBoxDenomination";
            textBoxDenomination.Size = new Size(100, 23);
            textBoxDenomination.TabIndex = 0;
            // 
            // textBoxQuantity
            // 
            textBoxQuantity.Location = new Point(155, 105);
            textBoxQuantity.Name = "textBoxQuantity";
            textBoxQuantity.Size = new Size(100, 23);
            textBoxQuantity.TabIndex = 1;
            // 
            // textBoxEuroRate
            // 
            textBoxEuroRate.Location = new Point(155, 159);
            textBoxEuroRate.Name = "textBoxEuroRate";
            textBoxEuroRate.Size = new Size(100, 23);
            textBoxEuroRate.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(78, 55);
            label1.Name = "label1";
            label1.Size = new Size(55, 15);
            label1.TabIndex = 3;
            label1.Text = "Номінал";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(78, 105);
            label2.Name = "label2";
            label2.Size = new Size(56, 15);
            label2.TabIndex = 4;
            label2.Text = "Кількість";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(78, 159);
            label3.Name = "label3";
            label3.Size = new Size(62, 15);
            label3.TabIndex = 5;
            label3.Text = "Курс євро";
            // 
            // buttonCalculate
            // 
            buttonCalculate.Location = new Point(155, 216);
            buttonCalculate.Name = "buttonCalculate";
            buttonCalculate.Size = new Size(85, 23);
            buttonCalculate.TabIndex = 6;
            buttonCalculate.Text = "Розрахувати";
            buttonCalculate.UseVisualStyleBackColor = true;
            buttonCalculate.Click += buttonCalculate_Click_1;
            // 
            // textBoxOutput
            // 
            textBoxOutput.Location = new Point(311, 52);
            textBoxOutput.Multiline = true;
            textBoxOutput.Name = "textBoxOutput";
            textBoxOutput.Size = new Size(253, 149);
            textBoxOutput.TabIndex = 7;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(textBoxOutput);
            Controls.Add(buttonCalculate);
            Controls.Add(label2);
            Controls.Add(label3);
            Controls.Add(label1);
            Controls.Add(textBoxEuroRate);
            Controls.Add(textBoxQuantity);
            Controls.Add(textBoxDenomination);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBoxDenomination;
        private TextBox textBoxQuantity;
        private TextBox textBoxEuroRate;
        private Label label1;
        private Label label2;
        private Label label3;
        private Button buttonCalculate;
        private TextBox textBoxOutput;
    }
}
