using System;
using System.Drawing;
using System.Windows.Forms;
using HelpdeskLite.DAL;
using HelpdeskLite.DTO;

namespace HelpdeskLite.GUI
{
    public class frmLogin : Form
    {
        private AuthDAL authDAL = new AuthDAL();
        private TextBox txtUser, txtPass;
        private Button btnLogin;

        public frmLogin()
        {
            this.Text = "Đăng nhập HelpdeskLite";
            this.Size = new Size(380, 240);
            this.StartPosition = FormStartPosition.CenterScreen;

            Label lbl1 = new Label { Text = "Tên đăng nhập:", Location = new Point(30, 35), AutoSize = true };
            txtUser = new TextBox { Location = new Point(140, 32), Width = 180, Text = "admin" };

            Label lbl2 = new Label { Text = "Mật khẩu:", Location = new Point(30, 80), AutoSize = true };
            txtPass = new TextBox { Location = new Point(140, 77), Width = 180, PasswordChar = '*', Text = "123456" };

            btnLogin = new Button { Text = "Đăng nhập", Location = new Point(140, 125), Width = 110, Height = 35 };
            btnLogin.Click += BtnLogin_Click;

            this.Controls.Add(lbl1);
            this.Controls.Add(txtUser);
            this.Controls.Add(lbl2);
            this.Controls.Add(txtPass);
            this.Controls.Add(btnLogin);
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            NguoiDungDTO user = authDAL.DangNhap(txtUser.Text.Trim(), txtPass.Text.Trim());
            if (user != null)
            {
                this.Hide();
                frmMain f = new frmMain(user);
                f.FormClosed += (s, args) => this.Close();
                f.Show();
            }
            else
            {
                MessageBox.Show("Sai tài khoản hoặc mật khẩu!");
            }
        }
    }
}