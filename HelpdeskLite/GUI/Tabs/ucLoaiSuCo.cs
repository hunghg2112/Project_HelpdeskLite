using System;
using System.Drawing;
using System.Windows.Forms;
using HelpdeskLite.BUS;

namespace HelpdeskLite.GUI.Tabs
{
    public class ucLoaiSuCo : UserControl
    {
        private LoaiSuCoBUS bus = new LoaiSuCoBUS();
        private TextBox txtMaLoai, txtTenLoai;
        private Button btnThem, btnSua, btnXoa, btnLamMoi;
        private DataGridView dgvLoaiSuCo;

        public ucLoaiSuCo()
        {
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

            Label lbl1 = new Label { Text = "Mã loại sự cố:", Location = new Point(10, 15), AutoSize = true };
            txtMaLoai = new TextBox { Location = new Point(10, 40), Width = 300, ReadOnly = true, BackColor = Color.WhiteSmoke };

            Label lbl2 = new Label { Text = "Tên loại sự cố:", Location = new Point(10, 85), AutoSize = true };
            txtTenLoai = new TextBox { Location = new Point(10, 110), Width = 300 };

            btnThem = new Button { Text = "Thêm mới", Location = new Point(10, 160), Width = 140, Height = 38, BackColor = Color.LightGreen };
            btnThem.Click += BtnThem_Click;

            btnSua = new Button { Text = "Cập nhật", Location = new Point(170, 160), Width = 140, Height = 38, BackColor = Color.Khaki };
            btnSua.Click += BtnSua_Click;

            btnXoa = new Button { Text = "Xóa loại", Location = new Point(10, 210), Width = 140, Height = 38, BackColor = Color.LightCoral };
            btnXoa.Click += BtnXoa_Click;

            btnLamMoi = new Button { Text = "Làm mới", Location = new Point(170, 210), Width = 140, Height = 38, BackColor = Color.LightSkyBlue };
            btnLamMoi.Click += (s, e) => LamMoiForm();

            pnlLeft.Controls.AddRange(new Control[] { lbl1, txtMaLoai, lbl2, txtTenLoai, btnThem, btnSua, btnXoa, btnLamMoi });

            dgvLoaiSuCo = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };
            dgvLoaiSuCo.CellClick += DgvLoaiSuCo_CellClick;

            layout.Controls.Add(pnlLeft, 0, 0);
            layout.Controls.Add(dgvLoaiSuCo, 1, 0);
            this.Controls.Add(layout);
        }

        public void LoadData()
        {
            dgvLoaiSuCo.DataSource = bus.GetAll();
        }

        private void LamMoiForm()
        {
            txtMaLoai.Clear();
            txtTenLoai.Clear();
            txtTenLoai.Focus();
        }

        private void DgvLoaiSuCo_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvLoaiSuCo.Rows[e.RowIndex];
                txtMaLoai.Text = row.Cells["Mã Loại"].Value.ToString();
                txtTenLoai.Text = row.Cells["Tên Loại Sự Cố"].Value.ToString();
            }
        }

        private void BtnThem_Click(object sender, EventArgs e)
        {
            if (bus.Them(txtTenLoai.Text, out string msg))
            {
                MessageBox.Show(msg, "Thông báo");
                LamMoiForm();
                LoadData();
            }
            else MessageBox.Show(msg, "Cảnh báo");
        }

        private void BtnSua_Click(object sender, EventArgs e)
        {
            int.TryParse(txtMaLoai.Text, out int maLoai);
            if (bus.Sua(maLoai, txtTenLoai.Text, out string msg))
            {
                MessageBox.Show(msg, "Thông báo");
                LamMoiForm();
                LoadData();
            }
            else MessageBox.Show(msg, "Cảnh báo");
        }

        private void BtnXoa_Click(object sender, EventArgs e)
        {
            int.TryParse(txtMaLoai.Text, out int maLoai);
            if (maLoai > 0 && MessageBox.Show("Bạn có chắc muốn xóa loại sự cố này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                if (bus.Xoa(maLoai, out string msg))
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