namespace bai3
{
    partial class HienThi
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(HienThi));
            lblTK = new Label();
            lblEmail = new Label();
            txtTK = new TextBox();
            txtEmail = new TextBox();
            btnĐX = new Button();
            lblNS = new Label();
            txtNS = new TextBox();
            lblFullName = new Label();
            textBox1 = new TextBox();
            SuspendLayout();
            // 
            // lblTK
            // 
            lblTK.BackColor = Color.Transparent;
            lblTK.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Bold);
            lblTK.Location = new Point(129, 134);
            lblTK.Name = "lblTK";
            lblTK.Size = new Size(147, 25);
            lblTK.TabIndex = 0;
            lblTK.Text = "Tên Tài Khoản";
            // 
            // lblEmail
            // 
            lblEmail.BackColor = Color.Transparent;
            lblEmail.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Bold);
            lblEmail.Location = new Point(129, 231);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(147, 25);
            lblEmail.TabIndex = 1;
            lblEmail.Text = "Email";
            lblEmail.Click += label2_Click;
            // 
            // txtTK
            // 
            txtTK.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Bold);
            txtTK.Location = new Point(337, 134);
            txtTK.Multiline = true;
            txtTK.Name = "txtTK";
            txtTK.Size = new Size(304, 34);
            txtTK.TabIndex = 2;
            // 
            // txtEmail
            // 
            txtEmail.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Bold);
            txtEmail.Location = new Point(337, 228);
            txtEmail.Multiline = true;
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(304, 34);
            txtEmail.TabIndex = 3;
            // 
            // btnĐX
            // 
            btnĐX.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Bold);
            btnĐX.Location = new Point(618, 471);
            btnĐX.Name = "btnĐX";
            btnĐX.Size = new Size(149, 45);
            btnĐX.TabIndex = 4;
            btnĐX.Text = "Đăng Xuất";
            btnĐX.UseVisualStyleBackColor = true;
            btnĐX.Click += btnĐX_Click;
            // 
            // lblNS
            // 
            lblNS.BackColor = Color.Transparent;
            lblNS.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNS.Location = new Point(129, 322);
            lblNS.Name = "lblNS";
            lblNS.Size = new Size(142, 25);
            lblNS.TabIndex = 5;
            lblNS.Text = "Ngày Sinh";
            lblNS.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtNS
            // 
            txtNS.Location = new Point(337, 321);
            txtNS.Multiline = true;
            txtNS.Name = "txtNS";
            txtNS.Size = new Size(304, 34);
            txtNS.TabIndex = 6;
            // 
            // lblFullName
            // 
            lblFullName.BackColor = Color.Transparent;
            lblFullName.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFullName.Location = new Point(126, 399);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(145, 40);
            lblFullName.TabIndex = 7;
            lblFullName.Text = "FullName";
            lblFullName.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(337, 405);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(304, 34);
            textBox1.TabIndex = 8;
            // 
            // HienThi
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(805, 570);
            Controls.Add(textBox1);
            Controls.Add(lblFullName);
            Controls.Add(txtNS);
            Controls.Add(lblNS);
            Controls.Add(btnĐX);
            Controls.Add(txtEmail);
            Controls.Add(txtTK);
            Controls.Add(lblEmail);
            Controls.Add(lblTK);
            Name = "HienThi";
            Text = "1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTK;
        private Label lblEmail;
        private TextBox txtTK;
        private TextBox txtEmail;
        private Button btnĐX;
        private Label lblNS;
        private TextBox txtNS;
        private Label lblFullName;
        private TextBox textBox1;
    }
}