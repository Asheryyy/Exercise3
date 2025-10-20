namespace bai3
{
    partial class DangKi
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DangKi));
            lblTK = new Label();
            lblMK = new Label();
            lblNLMK = new Label();
            txtTK = new TextBox();
            txtMK = new TextBox();
            txtNLMK = new TextBox();
            btnĐK = new Button();
            errorProvider1 = new ErrorProvider(components);
            dateTimePicker1 = new DateTimePicker();
            lblNS = new Label();
            lblFullName = new Label();
            txtFullName = new TextBox();
            txtEmail = new TextBox();
            lblEmail = new Label();
            btnShow = new Button();
            btnHide = new Button();
            btnShow1 = new Button();
            btnHide1 = new Button();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // lblTK
            // 
            lblTK.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Bold);
            lblTK.Location = new Point(161, 105);
            lblTK.Name = "lblTK";
            lblTK.Size = new Size(94, 49);
            lblTK.TabIndex = 0;
            lblTK.Text = "Tài Khoản";
            lblTK.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblMK
            // 
            lblMK.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Bold);
            lblMK.Location = new Point(161, 190);
            lblMK.Name = "lblMK";
            lblMK.Size = new Size(94, 48);
            lblMK.TabIndex = 1;
            lblMK.Text = "Mật Khẩu";
            lblMK.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblNLMK
            // 
            lblNLMK.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Bold);
            lblNLMK.Location = new Point(161, 267);
            lblNLMK.Name = "lblNLMK";
            lblNLMK.Size = new Size(94, 42);
            lblNLMK.TabIndex = 2;
            lblNLMK.Text = "Nhập Lại Mật Khẩu";
            lblNLMK.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtTK
            // 
            txtTK.Location = new Point(340, 116);
            txtTK.Multiline = true;
            txtTK.Name = "txtTK";
            txtTK.Size = new Size(302, 34);
            txtTK.TabIndex = 3;
            // 
            // txtMK
            // 
            txtMK.Location = new Point(340, 190);
            txtMK.Multiline = true;
            txtMK.Name = "txtMK";
            txtMK.Size = new Size(302, 34);
            txtMK.TabIndex = 4;
            txtMK.TextChanged += txtMK_TextChanged;
            // 
            // txtNLMK
            // 
            txtNLMK.Location = new Point(340, 267);
            txtNLMK.Multiline = true;
            txtNLMK.Name = "txtNLMK";
            txtNLMK.Size = new Size(302, 34);
            txtNLMK.TabIndex = 5;
            txtNLMK.TextChanged += txtNLMK_TextChanged;
            // 
            // btnĐK
            // 
            btnĐK.Location = new Point(399, 675);
            btnĐK.Name = "btnĐK";
            btnĐK.Size = new Size(131, 51);
            btnĐK.TabIndex = 6;
            btnĐK.Text = "Đăng Kí";
            btnĐK.UseVisualStyleBackColor = true;
            btnĐK.Click += btnĐK_Click;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(340, 586);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(302, 27);
            dateTimePicker1.TabIndex = 7;
            // 
            // lblNS
            // 
            lblNS.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNS.Location = new Point(161, 560);
            lblNS.Name = "lblNS";
            lblNS.Size = new Size(167, 64);
            lblNS.TabIndex = 8;
            lblNS.Text = "Ngày Tháng Năm Sinh";
            lblNS.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblFullName
            // 
            lblFullName.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFullName.Location = new Point(161, 382);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(94, 43);
            lblFullName.TabIndex = 9;
            lblFullName.Text = "FullName";
            lblFullName.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtFullName
            // 
            txtFullName.Location = new Point(340, 382);
            txtFullName.Multiline = true;
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(299, 34);
            txtFullName.TabIndex = 10;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(340, 482);
            txtEmail.Multiline = true;
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(299, 34);
            txtEmail.TabIndex = 11;
            // 
            // lblEmail
            // 
            lblEmail.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEmail.Location = new Point(161, 485);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(94, 25);
            lblEmail.TabIndex = 12;
            lblEmail.Text = "Email";
            // 
            // btnShow
            // 
            btnShow.Image = (Image)resources.GetObject("btnShow.Image");
            btnShow.Location = new Point(600, 189);
            btnShow.Name = "btnShow";
            btnShow.Size = new Size(42, 35);
            btnShow.TabIndex = 13;
            btnShow.UseVisualStyleBackColor = true;
            btnShow.Click += btnShow_Click;
            // 
            // btnHide
            // 
            btnHide.Image = (Image)resources.GetObject("btnHide.Image");
            btnHide.Location = new Point(600, 190);
            btnHide.Name = "btnHide";
            btnHide.Size = new Size(42, 35);
            btnHide.TabIndex = 14;
            btnHide.UseVisualStyleBackColor = true;
            btnHide.Click += btnHide_Click;
            // 
            // btnShow1
            // 
            btnShow1.Image = (Image)resources.GetObject("btnShow1.Image");
            btnShow1.Location = new Point(600, 266);
            btnShow1.Name = "btnShow1";
            btnShow1.Size = new Size(42, 35);
            btnShow1.TabIndex = 15;
            btnShow1.UseVisualStyleBackColor = true;
            btnShow1.Click += btnShow1_Click;
            // 
            // btnHide1
            // 
            btnHide1.Image = (Image)resources.GetObject("btnHide1.Image");
            btnHide1.Location = new Point(600, 266);
            btnHide1.Name = "btnHide1";
            btnHide1.Size = new Size(42, 35);
            btnHide1.TabIndex = 16;
            btnHide1.UseVisualStyleBackColor = true;
            btnHide1.Click += btnHide1_Click;
            // 
            // DangKi
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1039, 761);
            Controls.Add(btnHide1);
            Controls.Add(btnShow1);
            Controls.Add(btnHide);
            Controls.Add(btnShow);
            Controls.Add(lblEmail);
            Controls.Add(txtEmail);
            Controls.Add(txtFullName);
            Controls.Add(lblFullName);
            Controls.Add(lblNS);
            Controls.Add(dateTimePicker1);
            Controls.Add(btnĐK);
            Controls.Add(txtNLMK);
            Controls.Add(txtMK);
            Controls.Add(txtTK);
            Controls.Add(lblNLMK);
            Controls.Add(lblMK);
            Controls.Add(lblTK);
            Name = "DangKi";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "DangKi";
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTK;
        private Label lblMK;
        private Label lblNLMK;
        private TextBox txtTK;
        private TextBox txtMK;
        private TextBox txtNLMK;
        private Button btnĐK;
        private ErrorProvider errorProvider1;
        private Label lblNS;
        private DateTimePicker dateTimePicker1;
        private TextBox txtFullName;
        private Label lblFullName;
        private Label lblEmail;
        private TextBox txtEmail;
        private Button btnHide1;
        private Button btnShow1;
        private Button btnHide;
        private Button btnShow;
    }
}