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
        private CheckBox chkHienMatKhau;
        private Button btnLogin, btnThoat;
        private Panel pnlLogin;

        public frmLogin()
        {
            this.Text = "Đăng nhập HelpdeskLite";
            this.Size = new Size(520, 410);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(240, 244, 248);

            // Khung thẻ trắng chứa toàn bộ nội dung đăng nhập
            pnlLogin = new Panel
            {
                Size = new Size(400, 310),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            // 1. Phần tiêu đề (Header)
            Label lblTitle = new Label
            {
                Text = "HELPDESK LITE",
                Location = new Point(0, 18),
                Size = new Size(400, 32),
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = Color.FromArgb(25, 118, 210),
                TextAlign = ContentAlignment.MiddleCenter
            };

            Label lblSub = new Label
            {
                Text = "Hệ thống Quản lý & Hỗ trợ Sự cố CNTT",
                Location = new Point(0, 50),
                Size = new Size(400, 20),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Regular),
                ForeColor = Color.DimGray,
                TextAlign = ContentAlignment.MiddleCenter
            };

            Panel line = new Panel
            {
                Location = new Point(30, 80),
                Size = new Size(340, 1),
                BackColor = Color.Gainsboro
            };

            // 2. Khu vực nhập tài khoản & mật khẩu
            Label lbl1 = new Label { Text = "Tên đăng nhập:", Location = new Point(30, 100), AutoSize = true, Font = new Font("Segoe UI", 9.5F) };
            txtUser = new TextBox { Location = new Point(145, 97), Width = 225, Font = new Font("Segoe UI", 10F), Text = "admin" };

            Label lbl2 = new Label { Text = "Mật khẩu:", Location = new Point(30, 142), AutoSize = true, Font = new Font("Segoe UI", 9.5F) };
            txtPass = new TextBox { Location = new Point(145, 139), Width = 225, Font = new Font("Segoe UI", 10F), PasswordChar = '*', Text = "123456" };

            chkHienMatKhau = new CheckBox
            {
                Text = "Hiện mật khẩu",
                Location = new Point(145, 172),
                AutoSize = true,
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.DimGray
            };
            chkHienMatKhau.CheckedChanged += (s, e) =>
            {
                txtPass.PasswordChar = chkHienMatKhau.Checked ? '\0' : '*';
            };

            // 3. Hàng nút bấm cân đối
            btnLogin = new Button
            {
                Text = "Đăng nhập",
                Location = new Point(145, 208),
                Width = 115,
                Height = 36,
                BackColor = Color.FromArgb(25, 118, 210),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Click += BtnLogin_Click;

            btnThoat = new Button
            {
                Text = "Thoát",
                Location = new Point(270, 208),
                Width = 100,
                Height = 36,
                BackColor = Color.WhiteSmoke,
                ForeColor = Color.Black,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F),
                Cursor = Cursors.Hand
            };
            btnThoat.FlatAppearance.BorderColor = Color.LightGray;
            btnThoat.Click += (s, e) => Application.Exit();

            // 4. Ghi chú tài khoản test ở đáy khung
            Label lblFooter = new Label
            {
                Text = "Tài khoản mẫu: admin / it / nv  (Mật khẩu: 123456)",
                Location = new Point(0, 268),
                Size = new Size(400, 20),
                Font = new Font("Segoe UI", 8.5F, FontStyle.Italic),
                ForeColor = Color.Gray,
                TextAlign = ContentAlignment.MiddleCenter
            };

            pnlLogin.Controls.AddRange(new Control[]
            {
                lblTitle, lblSub, line,
                lbl1, txtUser, lbl2, txtPass, chkHienMatKhau,
                btnLogin, btnThoat, lblFooter
            });
            this.Controls.Add(pnlLogin);

            this.Load += (s, e) => CanGiua();
            this.Resize += (s, e) => CanGiua();
            this.AcceptButton = btnLogin;
        }

        private void CanGiua()
        {
            pnlLogin.Left = (this.ClientSize.Width - pnlLogin.Width) / 2;
            pnlLogin.Top = (this.ClientSize.Height - pnlLogin.Height) / 2;
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            // Kiểm tra bỏ trống trước khi gọi SQL
            if (string.IsNullOrWhiteSpace(txtUser.Text) || string.IsNullOrWhiteSpace(txtPass.Text))
            {
                MessageBox.Show(
                    "Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu!",
                    "Cảnh báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtUser.Focus();
                return;
            }

            NguoiDungDTO user = authDAL.DangNhap(txtUser.Text.Trim(), txtPass.Text.Trim());
            if (user != null)
            {
                this.Hide();
                frmMain f = new frmMain(user);
                f.FormClosed += (s, args) =>
                {
                    if (f.IsLogout)
                    {
                        txtPass.Clear();
                        this.Show();
                        txtUser.Focus();
                    }
                    else
                    {
                        this.Close(); // Bấm dấu X trên frmMain thì thoát hẳn ứng dụng
                    }
                };
                f.Show();
            }
            else
            {
                MessageBox.Show(
                    "Sai tài khoản hoặc mật khẩu!",
                    "Cảnh báo đăng nhập",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtPass.Clear();
                txtPass.Focus();
            }
        }

    }
}