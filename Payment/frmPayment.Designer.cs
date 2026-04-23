namespace Payment
{
    partial class frmPayment
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            rdoCreditCard = new RadioButton();
            rdoBillCustomer = new RadioButton();
            label1 = new Label();
            Billing = new GroupBox();
            lstCreditCardType = new ListBox();
            txtCardNumber = new TextBox();
            label2 = new Label();
            cboExpirationMonth = new ComboBox();
            cboExpirationYear = new ComboBox();
            label3 = new Label();
            chkDefault = new CheckBox();
            btnOK = new Button();
            btnCancel = new Button();
            Billing.SuspendLayout();
            SuspendLayout();
            // 
            // rdoCreditCard
            // 
            rdoCreditCard.AutoSize = true;
            rdoCreditCard.Location = new Point(19, 35);
            rdoCreditCard.Name = "rdoCreditCard";
            rdoCreditCard.Size = new Size(85, 19);
            rdoCreditCard.TabIndex = 0;
            rdoCreditCard.TabStop = true;
            rdoCreditCard.Text = "Credit Card";
            rdoCreditCard.UseVisualStyleBackColor = true;
            // 
            // rdoBillCustomer
            // 
            rdoBillCustomer.AutoSize = true;
            rdoBillCustomer.Location = new Point(150, 35);
            rdoBillCustomer.Name = "rdoBillCustomer";
            rdoBillCustomer.Size = new Size(96, 19);
            rdoBillCustomer.TabIndex = 1;
            rdoBillCustomer.TabStop = true;
            rdoBillCustomer.Text = "Bill Customer";
            rdoBillCustomer.UseVisualStyleBackColor = true;
            rdoBillCustomer.Click += Billing_CheckedChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 110);
            label1.Name = "label1";
            label1.Size = new Size(94, 15);
            label1.TabIndex = 2;
            label1.Text = "Credit card type:";
            label1.Click += label1_Click;
            // 
            // Billing
            // 
            Billing.Controls.Add(rdoCreditCard);
            Billing.Controls.Add(rdoBillCustomer);
            Billing.Location = new Point(12, 12);
            Billing.Name = "Billing";
            Billing.Size = new Size(263, 82);
            Billing.TabIndex = 3;
            Billing.TabStop = false;
            Billing.Text = "Billing";
            // 
            // lstCreditCardType
            // 
            lstCreditCardType.FormattingEnabled = true;
            lstCreditCardType.ItemHeight = 15;
            lstCreditCardType.Items.AddRange(new object[] { "Visa", "Mastercard", "American Express" });
            lstCreditCardType.Location = new Point(112, 110);
            lstCreditCardType.Name = "lstCreditCardType";
            lstCreditCardType.Size = new Size(163, 64);
            lstCreditCardType.TabIndex = 4;
            // 
            // txtCardNumber
            // 
            txtCardNumber.Location = new Point(112, 192);
            txtCardNumber.Name = "txtCardNumber";
            txtCardNumber.Size = new Size(163, 23);
            txtCardNumber.TabIndex = 5;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 195);
            label2.Name = "label2";
            label2.Size = new Size(80, 15);
            label2.TabIndex = 6;
            label2.Text = "Card number:";
            // 
            // cboExpirationMonth
            // 
            cboExpirationMonth.FormattingEnabled = true;
            cboExpirationMonth.Items.AddRange(new object[] { "January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December" });
            cboExpirationMonth.Location = new Point(112, 232);
            cboExpirationMonth.Name = "cboExpirationMonth";
            cboExpirationMonth.Size = new Size(70, 23);
            cboExpirationMonth.TabIndex = 7;
            // 
            // cboExpirationYear
            // 
            cboExpirationYear.FormattingEnabled = true;
            cboExpirationYear.Items.AddRange(new object[] { "2026", "2027", "2028", "2029", "2030", "2031", "2032", "2033", "2034", "2035", "2036", "2037", "2038", "2039", "2040", "2041", "2042", "2043", "2044", "2045" });
            cboExpirationYear.Location = new Point(205, 232);
            cboExpirationYear.Name = "cboExpirationYear";
            cboExpirationYear.Size = new Size(70, 23);
            cboExpirationYear.TabIndex = 8;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 235);
            label3.Name = "label3";
            label3.Size = new Size(88, 15);
            label3.TabIndex = 9;
            label3.Text = "Expiration date:";
            // 
            // chkDefault
            // 
            chkDefault.AutoSize = true;
            chkDefault.Location = new Point(12, 272);
            chkDefault.Name = "chkDefault";
            chkDefault.Size = new Size(177, 19);
            chkDefault.TabIndex = 10;
            chkDefault.Text = "Set as default billing method";
            chkDefault.UseVisualStyleBackColor = true;
            // 
            // btnOK
            // 
            btnOK.Location = new Point(112, 310);
            btnOK.Name = "btnOK";
            btnOK.Size = new Size(75, 23);
            btnOK.TabIndex = 11;
            btnOK.Text = "OK";
            btnOK.UseVisualStyleBackColor = true;
            btnOK.Click += btnOK_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(200, 310);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(75, 23);
            btnCancel.TabIndex = 12;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // frmPayment
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(291, 345);
            Controls.Add(btnCancel);
            Controls.Add(btnOK);
            Controls.Add(chkDefault);
            Controls.Add(label3);
            Controls.Add(cboExpirationYear);
            Controls.Add(cboExpirationMonth);
            Controls.Add(label2);
            Controls.Add(txtCardNumber);
            Controls.Add(lstCreditCardType);
            Controls.Add(Billing);
            Controls.Add(label1);
            Name = "frmPayment";
            Text = "Payment";
            Billing.ResumeLayout(false);
            Billing.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private RadioButton rdoCreditCard;
        private RadioButton rdoBillCustomer;
        private Label label1;
        private GroupBox Billing;
        private ListBox lstCreditCardType;
        private TextBox txtCardNumber;
        private Label label2;
        private ComboBox cboExpirationMonth;
        private ComboBox cboExpirationYear;
        private Label label3;
        private CheckBox chkDefault;
        private Button btnOK;
        private Button btnCancel;
    }
}