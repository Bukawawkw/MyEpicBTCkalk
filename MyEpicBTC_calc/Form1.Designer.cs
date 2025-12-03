namespace MyEpicBTC_calc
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
            bitcoinAmountInput = new TextBox();
            label1 = new Label();
            label2 = new Label();
            currencySelector = new ComboBox();
            button1 = new Button();
            bitcoinResultLabel = new Label();
            resultDisplayLabel = new Label();
            SuspendLayout();
            // 
            // bitcoinAmountInput
            // 
            bitcoinAmountInput.BackColor = Color.FromArgb(67, 76, 94);
            bitcoinAmountInput.BorderStyle = BorderStyle.FixedSingle;
            bitcoinAmountInput.ForeColor = Color.FromArgb(216, 222, 233);
            bitcoinAmountInput.Location = new Point(114, 81);
            bitcoinAmountInput.Name = "bitcoinAmountInput";
            bitcoinAmountInput.Size = new Size(296, 27);
            bitcoinAmountInput.TabIndex = 0;
            bitcoinAmountInput.TextChanged += textBox1_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.FromArgb(46, 52, 64);
            label1.BorderStyle = BorderStyle.FixedSingle;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(129, 161, 193);
            label1.Location = new Point(112, 47);
            label1.Name = "label1";
            label1.Size = new Size(114, 22);
            label1.TabIndex = 1;
            label1.Text = "Bitcoini kogus:";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            label1.Click += label1_Click_1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.FromArgb(46, 52, 64);
            label2.BorderStyle = BorderStyle.FixedSingle;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(129, 161, 193);
            label2.Location = new Point(112, 118);
            label2.Name = "label2";
            label2.Size = new Size(94, 22);
            label2.TabIndex = 1;
            label2.Text = "Sihtvaluuta:";
            // 
            // currencySelector
            // 
            currencySelector.BackColor = Color.FromArgb(67, 76, 94);
            currencySelector.Cursor = Cursors.Hand;
            currencySelector.DropDownStyle = ComboBoxStyle.DropDownList;
            currencySelector.FlatStyle = FlatStyle.Popup;
            currencySelector.ForeColor = Color.FromArgb(143, 188, 187);
            currencySelector.FormattingEnabled = true;
            currencySelector.Items.AddRange(new object[] { "USD", "EUR" });
            currencySelector.Location = new Point(113, 150);
            currencySelector.Name = "currencySelector";
            currencySelector.Size = new Size(297, 28);
            currencySelector.TabIndex = 2;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(47, 47, 47);
            button1.FlatAppearance.BorderColor = Color.FromArgb(128, 212, 170);
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.FromArgb(128, 212, 170);
            button1.Location = new Point(115, 367);
            button1.Name = "button1";
            button1.Size = new Size(295, 58);
            button1.TabIndex = 3;
            button1.Text = "Arvuta";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // bitcoinResultLabel
            // 
            bitcoinResultLabel.AutoSize = true;
            bitcoinResultLabel.BackColor = Color.FromArgb(59, 66, 82);
            bitcoinResultLabel.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            bitcoinResultLabel.ForeColor = Color.FromArgb(129, 161, 193);
            bitcoinResultLabel.Location = new Point(348, 324);
            bitcoinResultLabel.Name = "bitcoinResultLabel";
            bitcoinResultLabel.Size = new Size(59, 23);
            bitcoinResultLabel.TabIndex = 1;
            bitcoinResultLabel.Text = "label1";
            bitcoinResultLabel.Click += label1_Click_1;
            // 
            // resultDisplayLabel
            // 
            resultDisplayLabel.AutoSize = true;
            resultDisplayLabel.BackColor = Color.FromArgb(46, 52, 64);
            resultDisplayLabel.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            resultDisplayLabel.ForeColor = Color.FromArgb(129, 161, 193);
            resultDisplayLabel.Location = new Point(112, 323);
            resultDisplayLabel.Name = "resultDisplayLabel";
            resultDisplayLabel.Size = new Size(168, 25);
            resultDisplayLabel.TabIndex = 1;
            resultDisplayLabel.Text = "Arvutuse tulemus:";
            resultDisplayLabel.Click += label1_Click_1;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(46, 52, 64);
            ClientSize = new Size(518, 466);
            Controls.Add(button1);
            Controls.Add(currencySelector);
            Controls.Add(label2);
            Controls.Add(resultDisplayLabel);
            Controls.Add(bitcoinResultLabel);
            Controls.Add(label1);
            Controls.Add(bitcoinAmountInput);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox bitcoinAmountInput;
        private Label label1;
        private Label label2;
        private ComboBox currencySelector;
        private Button button1;
        private Label bitcoinResultLabel;
        private Label resultDisplayLabel;
    }
}
