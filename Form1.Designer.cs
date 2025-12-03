namespace MyEpicBTCCalc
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            bitcoinAmountInput = new TextBox();
            BTCLable = new Label();
            currencySelector = new ComboBox();
            toCurrencyLable = new Label();
            getRates = new Button();
            BTCResultLable = new Label();
            label1 = new Label();
            SuspendLayout();
            // 
            // bitcoinAmountInput
            // 
            bitcoinAmountInput.Location = new Point(218, 122);
            bitcoinAmountInput.Name = "bitcoinAmountInput";
            bitcoinAmountInput.Size = new Size(157, 23);
            bitcoinAmountInput.TabIndex = 0;
            // 
            // BTCLable
            // 
            BTCLable.AutoSize = true;
            BTCLable.Location = new Point(218, 93);
            BTCLable.Name = "BTCLable";
            BTCLable.Size = new Size(82, 15);
            BTCLable.TabIndex = 1;
            BTCLable.Text = "Bitcoini kogus";
            // 
            // currencySelector
            // 
            currencySelector.AutoCompleteCustomSource.AddRange(new string[] { "EUR", "USD" });
            currencySelector.FormattingEnabled = true;
            currencySelector.Location = new Point(217, 196);
            currencySelector.Name = "currencySelector";
            currencySelector.Size = new Size(146, 23);
            currencySelector.TabIndex = 2;
            // 
            // toCurrencyLable
            // 
            toCurrencyLable.AutoSize = true;
            toCurrencyLable.Location = new Point(218, 178);
            toCurrencyLable.Name = "toCurrencyLable";
            toCurrencyLable.Size = new Size(66, 15);
            toCurrencyLable.TabIndex = 3;
            toCurrencyLable.Text = "Sihtvaluuta";
            // 
            // getRates
            // 
            getRates.Location = new Point(218, 244);
            getRates.Name = "getRates";
            getRates.Size = new Size(138, 37);
            getRates.TabIndex = 4;
            getRates.Text = "Arvuta";
            getRates.UseVisualStyleBackColor = true;
            getRates.Click += button1_Click;
            // 
            // BTCResultLable
            // 
            BTCResultLable.AutoSize = true;
            BTCResultLable.Location = new Point(31, 421);
            BTCResultLable.Name = "BTCResultLable";
            BTCResultLable.Size = new Size(38, 15);
            BTCResultLable.TabIndex = 5;
            BTCResultLable.Text = "label1";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(27, 399);
            label1.Name = "label1";
            label1.Size = new Size(100, 15);
            label1.TabIndex = 6;
            label1.Text = "Arvutuse tulemus";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(566, 454);
            Controls.Add(label1);
            Controls.Add(BTCResultLable);
            Controls.Add(getRates);
            Controls.Add(toCurrencyLable);
            Controls.Add(currencySelector);
            Controls.Add(BTCLable);
            Controls.Add(bitcoinAmountInput);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox bitcoinAmountInput;
        private Label BTCLable;
        private ComboBox currencySelector;
        private Label toCurrencyLable;
        private Button getRates;
        private Label BTCResultLable;
        private Label label1;
    }
}
