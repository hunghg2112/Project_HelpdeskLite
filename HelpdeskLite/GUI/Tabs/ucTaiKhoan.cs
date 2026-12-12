using System;
using System.Drawing;
using System.Windows.Forms;
using HelpdeskLite.BUS;
using HelpdeskLite.DTO;

namespace HelpdeskLite.GUI.Tabs
{
    public class ucTaiKhoan : UserControl
    {
        private NguoiDungBUS bus = new NguoiDungBUS();
        private NguoiDungDTO currentUser;

        private TextBox txtMaND, txtHoTen, txtTenDangNhap, txtMatKhau;
        private ComboBox cboVaiTro;
        private Button btnThem, btnSua, btnXoa, btnLamMoi;
        private DataGridView dgvTaiKhoan;

        public ucTaiKhoan(NguoiDungDTO user)
        {
            this.currentUser = user;
            TaoGiaoDien();
            LoadData();
        }

        private void TaoGiaoDien()
        {
            // Chia bố cục 2 cột: Cột 1 cố định 340px cho form nhập, Cột 2 giãn 100% cho bảng
            TableLayoutPanel layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(10)
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 340F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

            Panel pnlLeft = new Panel { Dock = DockStyle.Fill };

            Label lbl0 = new Label { Text = "Mã người dùng:", Location = new Point(10, 10), AutoSize = true };
            txtMaND = new TextBox { Location = new Point(10, 32), Width = 300, ReadOnly = true, BackColor = Color.WhiteSmoke };

            Label lbl1 = new Label { Text = "Họ và tên:", Location = new Point(10, 65), AutoSize = true };
            txtHoTen = new TextBox { Location = new Point(10, 87), Width = 300 };

            Label lbl2 = new Label { Text = "Tên đăng nhập:", Location = new Point(10, 120), AutoSize = true };
            txtTenDangNhap = new TextBox { Location = new Point(10, 142), Width = 300 };

            Label lbl3 = new Label { Text = "Mật khẩu:", Location = new Point(10, 175), AutoSize = true };
            txtMatKhau = new TextBox { Location = new Point(10, 197), Width = 300 };

            Label lbl4 = new Label { Text = "Vai trò:", Location = new Point(10, 230), AutoSize = true };
            cboVaiTro = new ComboBox { Location = new Point(10, 252), Width = 300, DropDownStyle = ComboBoxStyle.DropDownList };
            cboVaiTro.Items.AddRange(new string[] { "Admin", "IT", "NhanVien" });
            cboVaiTro.SelectedIndex = 2;

            btnThem = new Button { Text = "Thêm tài khoản", Location = new Point(10, 300), Width = 140, Height = 38, BackColor = Color.LightGreen };
            btnThem.Click += BtnThem_Click;

            btnSua = new Button { Text = "Cập nhật", Location = new Point(170, 300), Width = 140, Height = 38, BackColor = Color.Khaki };
            btnSua.Click += BtnSua_Click;

            btnXoa = new Button { Text = "Xóa tài khoản", Location = new Point(10, 350), Width = 140, Height = 38, BackColor = Color.LightCoral };
            btnXoa.Click += BtnXoa_Click;

            btnLamMoi = new Button { Text = "Làm mới", Location = new Point(170, 350), Width = 140, Height = 38, BackColor = Color.LightSkyBlue };
            btnLamMoi.Click += (s, e) => LamMoiForm();

            pnlLeft.Controls.AddRange(new Control[] { lbl0, txtMaND, lbl1, txtHoTen, lbl2, txtTenDangNhap, lbl3, txtMatKhau, lbl4, cboVaiTro, btnThem, btnSua, btnXoa, btnLamMoi });

            dgvTaiKhoan = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };
            dgvTaiKhoan.CellClick += DgvTaiKhoan_CellClick;

            layout.Controls.Add(pnlLeft, 0, 0);
            layout.Controls.Add(dgvTaiKhoan, 1, 0);
            this.Controls.Add(layout);
        }

        public void LoadData()
        {
            dgvTaiKhoan.DataSource = bus.GetAll();
        }

        private void LamMoiForm()
        {
            txtMaND.Clear();
            txtHoTen.Clear();
            txtTenDangNhap.Clear();
            txtMatKhau.Clear();
            cboVaiTro.SelectedIndex = 2;
            txtHoTen.Focus();
        }

        private void DgvTaiKhoan_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvTaiKhoan.Rows[e.RowIndex];
                txtMaND.Text = row.Cells["Mã ND"].Value.ToString();
                txtHoTen.Text = row.Cells["Họ và Tên"].Value.ToString();
                txtTenDangNhap.Text = row.Cells["Tên Đăng Nhập"].Value.ToString();
                txtMatKhau.Text = row.Cells["Mật Khẩu"].Value.ToString();
                cboVaiTro.SelectedItem = row.Cells["Vai Trò"].Value.ToString();
            }
        }

        private void BtnThem_Click(object sender, EventArgs e)
        {
            NguoiDungDTO nd = new NguoiDungDTO
            {
                HoTen = txtHoTen.Text.Trim(),
                TenDangNhap = txtTenDangNhap.Text.Trim(),
                MatKhau = txtMatKhau.Text.Trim(),
                VaiTro = cboVaiTro.SelectedItem.ToString()
            };
            if (bus.Them(nd, out string msg))
            {
                MessageBox.Show(msg, "Thông báo");
                LamMoiForm();
                LoadData();
            }
            else MessageBox.Show(msg, "Cảnh báo");
        }

        private void BtnSua_Click(object sender, EventArgs e)
        {
            int.TryParse(txtMaND.Text, out int maND);
            NguoiDungDTO nd = new NguoiDungDTO
            {
                MaND = maND,
                HoTen = txtHoTen.Text.Trim(),
                TenDangNhap = txtTenDangNhap.Text.Trim(),
                MatKhau = txtMatKhau.Text.Trim(),
                VaiTro = cboVaiTro.SelectedItem.ToString()
            };
            if (bus.Sua(nd, out string msg))
            {
                MessageBox.Show(msg, "Thông báo");
                LamMoiForm();
                LoadData();
            }
            else MessageBox.Show(msg, "Cảnh báo");
        }

        private void BtnXoa_Click(object sender, EventArgs e)
        {
            int.TryParse(txtMaND.Text, out int maND);
            if (maND > 0 && MessageBox.Show("Bạn có chắc muốn xóa tài khoản này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                if (bus.Xoa(maND, currentUser.MaND, out string msg))
                {
                    MessageBox.Show(msg, "Thông báo");
                    LamMoiForm();
                    LoadData();
                }
                else MessageBox.Show(msg, "Lỗi");
            }
        }
    }
}