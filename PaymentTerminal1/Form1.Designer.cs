namespace PaymentTerminal1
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
            pnlHome = new Panel();
            lblTitle = new Label();
            btnAzercell = new Button();
            btnBakcell = new Button();
            btnNar = new Button();
            btnAzerishig = new Button();
            pnlPayment = new Panel();
            btn6 = new Button();
            btn3 = new Button();
            btn2 = new Button();
            btn8 = new Button();
            btn5 = new Button();
            btn1 = new Button();
            btn9 = new Button();
            btn7 = new Button();
            btn4 = new Button();
            btn0 = new Button();
            btnClear = new Button();
            btnBack = new Button();
            btnPay = new Button();
            txtAmount = new TextBox();
            lblAmountTitle = new Label();
            txtInput = new TextBox();
            lblInputTitle = new Label();
            lblServiceName = new Label();
            btnAzersu = new Button();
            btnAzerqaz = new Button();
            pnlHome.SuspendLayout();
            pnlPayment.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHome
            // 
            pnlHome.Controls.Add(lblTitle);
            pnlHome.Controls.Add(btnAzercell);
            pnlHome.Controls.Add(btnBakcell);
            pnlHome.Controls.Add(btnNar);
            pnlHome.Controls.Add(btnAzerishig);
            pnlHome.Controls.Add(btnAzersu);
            pnlHome.Controls.Add(btnAzerqaz);
            pnlHome.Controls.Add(pnlPayment);
            pnlHome.Dock = DockStyle.Fill;
            pnlHome.Location = new Point(0, 0);
            pnlHome.Name = "pnlHome";
            pnlHome.Size = new Size(1107, 623);
            pnlHome.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(413, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(259, 45);
            lblTitle.TabIndex = 4;
            lblTitle.Text = "Xidmətinizi seçin";
            // 
            // btnAzercell
            // 
            btnAzercell.BackColor = Color.FromArgb(192, 0, 192);
            btnAzercell.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAzercell.ForeColor = SystemColors.ButtonFace;
            btnAzercell.Location = new Point(353, 78);
            btnAzercell.Name = "btnAzercell";
            btnAzercell.Size = new Size(365, 66);
            btnAzercell.TabIndex = 0;
            btnAzercell.Text = "AZERCELL";
            btnAzercell.UseVisualStyleBackColor = false;
            btnAzercell.Click += Service_Click;
            // 
            // btnBakcell
            // 
            btnBakcell.BackColor = Color.Red;
            btnBakcell.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBakcell.ForeColor = SystemColors.ButtonFace;
            btnBakcell.Location = new Point(353, 167);
            btnBakcell.Name = "btnBakcell";
            btnBakcell.Size = new Size(365, 66);
            btnBakcell.TabIndex = 1;
            btnBakcell.Text = "BAKCELL";
            btnBakcell.UseVisualStyleBackColor = false;
            btnBakcell.Click += Service_Click;
            // 
            // btnNar
            // 
            btnNar.BackColor = Color.Crimson;
            btnNar.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnNar.ForeColor = SystemColors.ButtonFace;
            btnNar.Location = new Point(353, 261);
            btnNar.Name = "btnNar";
            btnNar.Size = new Size(365, 66);
            btnNar.TabIndex = 2;
            btnNar.Text = "NAR";
            btnNar.UseVisualStyleBackColor = false;
            btnNar.Click += Service_Click;
            // 
            // btnAzerishig
            // 
            btnAzerishig.BackColor = Color.FromArgb(192, 192, 0);
            btnAzerishig.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAzerishig.ForeColor = SystemColors.ButtonFace;
            btnAzerishig.Location = new Point(353, 352);
            btnAzerishig.Name = "btnAzerishig";
            btnAzerishig.Size = new Size(365, 66);
            btnAzerishig.TabIndex = 3;
            btnAzerishig.Text = "AZƏRİŞIQ";
            btnAzerishig.UseVisualStyleBackColor = false;
            btnAzerishig.Click += Service_Click;
            // 
            // pnlPayment
            // 
            pnlPayment.Controls.Add(btn6);
            pnlPayment.Controls.Add(btn3);
            pnlPayment.Controls.Add(btn2);
            pnlPayment.Controls.Add(btn8);
            pnlPayment.Controls.Add(btn5);
            pnlPayment.Controls.Add(btn1);
            pnlPayment.Controls.Add(btn9);
            pnlPayment.Controls.Add(btn7);
            pnlPayment.Controls.Add(btn4);
            pnlPayment.Controls.Add(btn0);
            pnlPayment.Controls.Add(btnClear);
            pnlPayment.Controls.Add(btnBack);
            pnlPayment.Controls.Add(btnPay);
            pnlPayment.Controls.Add(txtAmount);
            pnlPayment.Controls.Add(lblAmountTitle);
            pnlPayment.Controls.Add(txtInput);
            pnlPayment.Controls.Add(lblInputTitle);
            pnlPayment.Controls.Add(lblServiceName);
            pnlPayment.Dock = DockStyle.Fill;
            pnlPayment.Location = new Point(0, 0);
            pnlPayment.Name = "pnlPayment";
            pnlPayment.Size = new Size(1107, 623);
            pnlPayment.TabIndex = 0;
            pnlPayment.Visible = false;
            // 
            // btn6
            // 
            btn6.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn6.Location = new Point(614, 285);
            btn6.Name = "btn6";
            btn6.Size = new Size(75, 71);
            btn6.TabIndex = 17;
            btn6.Text = "6";
            btn6.UseVisualStyleBackColor = true;
            btn6.Click += Numpad_Click;
            // 
            // btn3
            // 
            btn3.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn3.Location = new Point(614, 202);
            btn3.Name = "btn3";
            btn3.Size = new Size(75, 71);
            btn3.TabIndex = 16;
            btn3.Text = "3";
            btn3.UseVisualStyleBackColor = true;
            btn3.Click += Numpad_Click;
            // 
            // btn2
            // 
            btn2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn2.Location = new Point(517, 202);
            btn2.Name = "btn2";
            btn2.Size = new Size(75, 71);
            btn2.TabIndex = 15;
            btn2.Text = "2";
            btn2.UseVisualStyleBackColor = true;
            btn2.Click += Numpad_Click;
            // 
            // btn8
            // 
            btn8.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn8.Location = new Point(517, 362);
            btn8.Name = "btn8";
            btn8.Size = new Size(75, 71);
            btn8.TabIndex = 14;
            btn8.Text = "8";
            btn8.UseVisualStyleBackColor = true;
            btn8.Click += Numpad_Click;
            // 
            // btn5
            // 
            btn5.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn5.Location = new Point(517, 285);
            btn5.Name = "btn5";
            btn5.Size = new Size(75, 71);
            btn5.TabIndex = 13;
            btn5.Text = "5";
            btn5.UseVisualStyleBackColor = true;
            btn5.Click += Numpad_Click;
            // 
            // btn1
            // 
            btn1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn1.Location = new Point(413, 202);
            btn1.Name = "btn1";
            btn1.Size = new Size(75, 71);
            btn1.TabIndex = 12;
            btn1.Text = "1";
            btn1.UseVisualStyleBackColor = true;
            btn1.Click += Numpad_Click;
            // 
            // btn9
            // 
            btn9.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn9.Location = new Point(614, 362);
            btn9.Name = "btn9";
            btn9.Size = new Size(75, 71);
            btn9.TabIndex = 11;
            btn9.Text = "9";
            btn9.UseVisualStyleBackColor = true;
            btn9.Click += Numpad_Click;
            // 
            // btn7
            // 
            btn7.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn7.Location = new Point(413, 362);
            btn7.Name = "btn7";
            btn7.Size = new Size(75, 71);
            btn7.TabIndex = 10;
            btn7.Text = "7";
            btn7.UseVisualStyleBackColor = true;
            btn7.Click += Numpad_Click;
            // 
            // btn4
            // 
            btn4.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn4.Location = new Point(413, 285);
            btn4.Name = "btn4";
            btn4.Size = new Size(75, 71);
            btn4.TabIndex = 9;
            btn4.Text = "4";
            btn4.UseVisualStyleBackColor = true;
            btn4.Click += Numpad_Click;
            // 
            // btn0
            // 
            btn0.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn0.Location = new Point(517, 439);
            btn0.Name = "btn0";
            btn0.Size = new Size(75, 71);
            btn0.TabIndex = 8;
            btn0.Text = "0";
            btn0.UseVisualStyleBackColor = true;
            btn0.Click += Numpad_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.Gold;
            btnClear.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnClear.ForeColor = SystemColors.ButtonHighlight;
            btnClear.Location = new Point(413, 439);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(75, 71);
            btnClear.TabIndex = 7;
            btnClear.Text = "SİL";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.Gray;
            btnBack.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnBack.ForeColor = SystemColors.ButtonFace;
            btnBack.Location = new Point(614, 439);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(75, 71);
            btnBack.TabIndex = 6;
            btnBack.Text = "GERI";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // btnPay
            // 
            btnPay.BackColor = Color.ForestGreen;
            btnPay.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPay.ForeColor = SystemColors.ButtonHighlight;
            btnPay.Location = new Point(413, 535);
            btnPay.Name = "btnPay";
            btnPay.Size = new Size(276, 85);
            btnPay.TabIndex = 5;
            btnPay.Text = "ÖDƏNİŞ ET";
            btnPay.UseVisualStyleBackColor = false;
            btnPay.Click += btnPay_Click;
            // 
            // txtAmount
            // 
            txtAmount.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtAmount.Location = new Point(144, 167);
            txtAmount.Name = "txtAmount";
            txtAmount.Size = new Size(911, 29);
            txtAmount.TabIndex = 4;
            txtAmount.Click += txtAmount_Click;
            // 
            // lblAmountTitle
            // 
            lblAmountTitle.AutoSize = true;
            lblAmountTitle.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAmountTitle.Location = new Point(144, 135);
            lblAmountTitle.Name = "lblAmountTitle";
            lblAmountTitle.Size = new Size(103, 21);
            lblAmountTitle.TabIndex = 3;
            lblAmountTitle.Text = "Məbləğ(AZN)";
            // 
            // txtInput
            // 
            txtInput.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtInput.Location = new Point(144, 89);
            txtInput.Name = "txtInput";
            txtInput.Size = new Size(910, 29);
            txtInput.TabIndex = 2;
            txtInput.Click += txtInput_Click;
            // 
            // lblInputTitle
            // 
            lblInputTitle.AutoSize = true;
            lblInputTitle.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblInputTitle.Location = new Point(144, 54);
            lblInputTitle.Name = "lblInputTitle";
            lblInputTitle.Size = new Size(172, 21);
            lblInputTitle.TabIndex = 1;
            lblInputTitle.Text = "Abonent Kodu / Nömrə";
            // 
            // lblServiceName
            // 
            lblServiceName.AutoSize = true;
            lblServiceName.Font = new Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblServiceName.Location = new Point(487, 30);
            lblServiceName.Name = "lblServiceName";
            lblServiceName.Size = new Size(92, 45);
            lblServiceName.TabIndex = 0;
            lblServiceName.Text = "QQQ";
            // 
            // btnAzersu
            // 
            btnAzersu.BackColor = Color.DodgerBlue;
            btnAzersu.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAzersu.ForeColor = SystemColors.ButtonFace;
            btnAzersu.Location = new Point(353, 439);
            btnAzersu.Name = "btnAzersu";
            btnAzersu.Size = new Size(365, 66);
            btnAzersu.TabIndex = 18;
            btnAzersu.Text = "AZƏRSU";
            btnAzersu.UseVisualStyleBackColor = false;
            btnAzersu.Click += Service_Click;
            // 
            // btnAzerqaz
            // 
            btnAzerqaz.BackColor = Color.DarkOrange;
            btnAzerqaz.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAzerqaz.ForeColor = SystemColors.ButtonFace;
            btnAzerqaz.Location = new Point(356, 531);
            btnAzerqaz.Name = "btnAzerqaz";
            btnAzerqaz.Size = new Size(369, 59);
            btnAzerqaz.TabIndex = 18;
            btnAzerqaz.Text = "AZƏRQAZ";
            btnAzerqaz.UseVisualStyleBackColor = false;
            btnAzerqaz.Click += Service_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1107, 623);
            Controls.Add(pnlHome);
            Name = "Form1";
            Text = "Form1";
            pnlHome.ResumeLayout(false);
            pnlHome.PerformLayout();
            pnlPayment.ResumeLayout(false);
            pnlPayment.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHome;
        private Panel pnlPayment;
        private Button btnBakcell;
        private Button btnAzercell;
        private Label lblTitle;
        private Button btnAzerishig;
        private Button btnNar;
        private Label lblServiceName;
        private TextBox txtInput;
        private Label lblInputTitle;
        private TextBox txtAmount;
        private Label lblAmountTitle;
        private Button btnBack;
        private Button btnPay;
        private Button btn6;
        private Button btn3;
        private Button btn2;
        private Button btn8;
        private Button btn5;
        private Button btn1;
        private Button btn9;
        private Button btn7;
        private Button btn4;
        private Button btn0;
        private Button btnClear;
        private Button btnAzersu;
        private Button btnAzerqaz;
    }
}


