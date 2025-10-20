namespace bai3
{
    partial class DangNhap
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DangNhap));
            btnĐN = new Button();
            btnDK = new Button();
            txtTK = new TextBox();
            txtMK = new TextBox();
            lblMK = new Label();
            lblTK = new Label();
            lblĐK = new Label();
            btnHide = new Button();
            btnShow = new Button();
            SuspendLayout();
            // 
            // btnĐN
            // 
            btnĐN.BackColor = Color.Lime;
            btnĐN.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Bold);
            btnĐN.Location = new Point(303, 404);
            btnĐN.Name = "btnĐN";
            btnĐN.Size = new Size(126, 40);
            btnĐN.TabIndex = 0;
            btnĐN.Text = "Đăng Nhập";
            btnĐN.UseVisualStyleBackColor = false;
            btnĐN.Click += button1_Click;
            // 
            // btnDK
            // 
            btnDK.BackColor = Color.Yellow;
            btnDK.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Bold);
            btnDK.Location = new Point(352, 514);
            btnDK.Name = "btnDK";
            btnDK.Size = new Size(111, 32);
            btnDK.TabIndex = 1;
            btnDK.Text = "Tại Đây";
            btnDK.UseVisualStyleBackColor = false;
            btnDK.Click += btnDK_Click;
            // 
            // txtTK
            // 
            txtTK.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Bold);
            txtTK.Location = new Point(260, 217);
            txtTK.Multiline = true;
            txtTK.Name = "txtTK";
            txtTK.Size = new Size(248, 34);
            txtTK.TabIndex = 2;
            // 
            // txtMK
            // 
            txtMK.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Bold);
            txtMK.Location = new Point(260, 297);
            txtMK.Multiline = true;
            txtMK.Name = "txtMK";
            txtMK.Size = new Size(248, 34);
            txtMK.TabIndex = 3;
            txtMK.TextChanged += txtMK_TextChanged;
            // 
            // lblMK
            // 
            lblMK.BackColor = Color.Transparent;
            lblMK.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Bold);
            lblMK.Location = new Point(118, 306);
            lblMK.Name = "lblMK";
            lblMK.Size = new Size(102, 25);
            lblMK.TabIndex = 4;
            lblMK.Text = "Mật Khẩu";
            lblMK.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTK
            // 
            lblTK.BackColor = Color.Transparent;
            lblTK.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Bold);
            lblTK.Location = new Point(118, 218);
            lblTK.Name = "lblTK";
            lblTK.Size = new Size(102, 25);
            lblTK.TabIndex = 5;
            lblTK.Text = "Tài Khoản";
            lblTK.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblĐK
            // 
            lblĐK.BackColor = Color.Transparent;
            lblĐK.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Bold);
            lblĐK.Location = new Point(186, 512);
            lblĐK.Name = "lblĐK";
            lblĐK.Size = new Size(160, 36);
            lblĐK.TabIndex = 6;
            lblĐK.Text = "Đăng kí tài khoản";
            lblĐK.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnHide
            // 
            btnHide.Image = (Image)resources.GetObject("btnHide.Image");
            btnHide.Location = new Point(470, 297);
            btnHide.Name = "btnHide";
            btnHide.Size = new Size(38, 34);
            btnHide.TabIndex = 7;
            btnHide.UseVisualStyleBackColor = true;
            btnHide.Click += btnHide_Click;
            // 
            // btnShow
            // 
            btnShow.Image = (Image)resources.GetObject("btnShow.Image");
            btnShow.Location = new Point(470, 297);
            btnShow.Name = "btnShow";
            btnShow.Size = new Size(38, 34);
            btnShow.TabIndex = 8;
            btnShow.UseVisualStyleBackColor = true;
            btnShow.Click += btnShow_Click;
            // 
            // DangNhap
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(740, 742);
            Controls.Add(btnShow);
            Controls.Add(btnHide);
            Controls.Add(lblĐK);
            Controls.Add(lblTK);
            Controls.Add(lblMK);
            Controls.Add(txtMK);
            Controls.Add(txtTK);
            Controls.Add(btnDK);
            Controls.Add(btnĐN);
            Name = "DangNhap";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "DangNhap";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnĐN;
        private Button btnDK;
        private TextBox txtTK;
        private TextBox txtMK;
        private Label lblMK;
        private Label lblTK;
        private Label lblĐK;
        private Button btnHide;
        private Button btnShow;
    }
}