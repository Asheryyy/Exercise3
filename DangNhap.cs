using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace bai3
{
    public partial class DangNhap : Form
    {
        public DangNhap()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (txtTK.Text == "" || txtMK.Text == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin.");
            }
            else
            {
                MessageBox.Show("Đăng nhập thành công!");
                HienThi htForm = new HienThi();
                htForm.Show();
                this.Hide();
            }
        }
        private void btnDK_Click(object sender, EventArgs e)
        {
            DangKi dkForm = new DangKi();
            dkForm.Show();
            this.Hide();
        }

        private void btnHide_Click(object sender, EventArgs e)
        {
            this.btnHide.Visible = false;
            this.btnShow.Visible = true;
            this.txtMK.PasswordChar = '\0';
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            this.btnShow.Visible = false;
            this.btnHide.Visible = true;
            this.txtMK.PasswordChar = '*';
        }

        private void txtMK_TextChanged(object sender, EventArgs e)
        {
            txtMK.PasswordChar = '*';
        }
    }
}
