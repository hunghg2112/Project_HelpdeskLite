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
            this.Size = new Size(460, 310);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 247, 250);

            // Panel thẻ đăng nhập trắng nằm giữa màn hình
            Panel pnlCard = new Panel
            {
                Size = new Size(380, 230),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblTitle = new Label
            {
                Text = "HỆ THỐNG QUẢN LÝ SỰ CỐ CNTT",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 102, 204),
                AutoSize = false,
                Size = new Size(380, 40),
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(0, 12)
            };

            Label lbl1 = new Label
            {
                Text = "Tên đăng nhập:",
                Location = new Point(25, 70),
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5f)
            };
            txtUser = new TextBox
            {
                Location = new Point(135, 67),
                Width = 210,
                Font = new Font("Segoe UI", 9.5f),
                Text = "admin"
            };

            Label lbl2 = new Label
            {
                Text = "Mật khẩu:",
                Location = new Point(25, 115),
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5f)
            };
            txtPass = new TextBox
            {
                Location = new Point(135, 112),
                Width = 210,
                Font = new Font("Segoe UI", 9.5f),
                PasswordChar = '*',
                Text = "123456"
            };

            btnLogin = new Button
            {
                Text = "Đăng nhập",
                Location = new Point(135, 160),
                Width = 210,
                Height = 36,
                BackColor = Color.FromArgb(0, 120, 215),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Click += BtnLogin_Click;

            // Cho phép nhấn phím Enter để đăng nhập luôn
            this.AcceptButton = btnLogin;

            pnlCard.Controls.AddRange(new Control[] { lblTitle, lbl1, txtUser, lbl2, txtPass, btnLogin });
            this.Controls.Add(pnlCard);

            // Tự động căn giữa khung đăng nhập khi mở hoặc phóng to cửa sổ
            CenterCard(pnlCard);
            this.Resize += (s, e) => CenterCard(pnlCard);
        }

        private void CenterCard(Panel card)
        {
            card.Location = new Point(
                Math.Max(0, (this.ClientSize.Width - card.Width) / 2),
                Math.Max(0, (this.ClientSize.Height - card.Height) / 2)
            );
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
                MessageBox.Show("Sai tài khoản hoặc mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}