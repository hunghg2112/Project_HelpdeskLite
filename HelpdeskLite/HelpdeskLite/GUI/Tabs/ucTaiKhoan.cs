using System;
using System.Drawing;
using System.Windows.Forms;
using HelpdeskLite.BUS;
using HelpdeskLite.DTO;

namespace HelpdeskLite.GUI.Tabs
{
    public class ucTaiKhoan : UserControl
    {
        private QuanTriBUS bus = new QuanTriBUS();
        private TextBox txtHoTen, txtUser, txtPass;
        private ComboBox cboVaiTro;
        private Button btnThem, btnXoa;
        private DataGridView dgvTaiKhoan;

        public ucTaiKhoan()
        {
            this.Size = new Size(1025, 570);

            this.Controls.Add(new Label { Text = "Họ và tên:", Location = new Point(20, 25), AutoSize = true });
            txtHoTen = new TextBox { Location = new Point(20, 50), Width = 260 };

            this.Controls.Add(new Label { Text = "Tên đăng nhập:", Location = new Point(20, 90), AutoSize = true });
            txtUser = new TextBox { Location = new Point(20, 115), Width = 260 };

            this.Controls.Add(new Label { Text = "Mật khẩu:", Location = new Point(20, 155), AutoSize = true });
            txtPass = new TextBox { Location = new Point(20, 180), Width = 260 };

            this.Controls.Add(new Label { Text = "Vai trò:", Location = new Point(20, 220), AutoSize = true });
            cboVaiTro = new ComboBox { Location = new Point(20, 245), Width = 260, DropDownStyle = ComboBoxStyle.DropDownList };
            cboVaiTro.Items.AddRange(new string[] { "NhanVien", "IT", "Admin" });
            cboVaiTro.SelectedIndex = 0;

            btnThem = new Button { Text = "Thêm tài khoản", Location = new Point(20, 295), Width = 125, Height = 38, BackColor = Color.LightGreen };
            btnThem.Click += BtnThem_Click;

            btnXoa = new Button { Text = "Xóa dòng chọn", Location = new Point(155, 295), Width = 125, Height = 38, BackColor = Color.LightCoral };
            btnXoa.Click += BtnXoa_Click;

            dgvTaiKhoan = new DataGridView
            {
                Location = new Point(310, 25),
                Size = new Size(690, 520),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };

            this.Controls.Add(txtHoTen);
            this.Controls.Add(txtUser);
            this.Controls.Add(txtPass);
            this.Controls.Add(cboVaiTro);
            this.Controls.Add(btnThem);
            this.Controls.Add(btnXoa);
            this.Controls.Add(dgvTaiKhoan);

            LoadData();
        }

        public void LoadData()
        {
            dgvTaiKhoan.DataSource = bus.GetDanhSachNguoiDung();
        }

        private void BtnThem_Click(object sender, EventArgs e)
        {
            NguoiDungDTO nd = new NguoiDungDTO
            {
                HoTen = txtHoTen.Text.Trim(),
                TenDangNhap = txtUser.Text.Trim(),
                MatKhau = txtPass.Text.Trim(),
                VaiTro = cboVaiTro.SelectedItem.ToString()
            };

            if (bus.ThemTaiKhoan(nd, out string tb))
            {
                MessageBox.Show(tb, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtHoTen.Clear();
                txtUser.Clear();
                txtPass.Clear();
                txtHoTen.Focus();
                LoadData();
            }
            else
            {
                MessageBox.Show(tb, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnXoa_Click(object sender, EventArgs e)
        {
            if (dgvTaiKhoan.CurrentRow == null || dgvTaiKhoan.CurrentRow.Cells["Mã"].Value == null)
            {
                MessageBox.Show("Vui lòng chọn một tài khoản cần xóa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int maND = Convert.ToInt32(dgvTaiKhoan.CurrentRow.Cells["Mã"].Value);
            string tenTK = dgvTaiKhoan.CurrentRow.Cells["Tài khoản"].Value.ToString();

            DialogResult confirm = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa tài khoản \"{tenTK}\" không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return;

            try
            {
                bus.XoaTaiKhoan(maND);
                MessageBox.Show("Đã xóa tài khoản thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
            }
            catch
            {
                MessageBox.Show(
                    "Không thể xóa tài khoản này vì đã có phiếu sự cố liên quan trong hệ thống!",
                    "Cảnh báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }
    }
}