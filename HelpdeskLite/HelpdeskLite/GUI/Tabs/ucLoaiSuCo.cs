using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using HelpdeskLite.BUS;

namespace HelpdeskLite.GUI.Tabs
{
    public class ucLoaiSuCo : UserControl
    {
        private QuanTriBUS bus = new QuanTriBUS();
        private DataTable dtLoaiSuCo;
        private TextBox txtTenLoai;
        private Button btnThem, btnXoa, btnLuu, btnTaiLai;
        private DataGridView dgvLoai;

        public ucLoaiSuCo()
        {
            TaoGiaoDien();
            LoadData();
        }

        private void TaoGiaoDien()
        {
            this.Size = new Size(1025, 570);

            Label lblTen = new Label
            {
                Text = "Tên loại sự cố:",
                Location = new Point(20, 25),
                AutoSize = true
            };

            txtTenLoai = new TextBox
            {
                Location = new Point(125, 22),
                Width = 280
            };
            txtTenLoai.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    BtnThem_Click(s, e);
                }
            };

            btnThem = new Button
            {
                Text = "Thêm",
                Location = new Point(420, 19),
                Width = 100,
                Height = 32,
                BackColor = Color.LightGreen
            };
            btnThem.Click += BtnThem_Click;

            btnXoa = new Button
            {
                Text = "Xóa dòng chọn",
                Location = new Point(530, 19),
                Width = 130,
                Height = 32,
                BackColor = Color.LightCoral
            };
            btnXoa.Click += BtnXoa_Click;

            btnLuu = new Button
            {
                Text = "Lưu sửa trên bảng",
                Location = new Point(670, 19),
                Width = 150,
                Height = 32,
                BackColor = Color.LightSkyBlue
            };
            btnLuu.Click += BtnLuu_Click;

            btnTaiLai = new Button
            {
                Text = "Tải lại",
                Location = new Point(830, 19),
                Width = 90,
                Height = 32
            };
            btnTaiLai.Click += (s, e) => LoadData();

            Label lblGhiChu = new Label
            {
                Text = "Mẹo: Nhấp đúp vào ô trên bảng để sửa trực tiếp tên loại sự cố rồi bấm 'Lưu sửa trên bảng'.",
                Location = new Point(20, 60),
                AutoSize = true,
                ForeColor = Color.DimGray
            };

            dgvLoai = new DataGridView
            {
                Location = new Point(20, 88),
                Size = new Size(980, 460),
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };

            this.Controls.Add(lblTen);
            this.Controls.Add(txtTenLoai);
            this.Controls.Add(btnThem);
            this.Controls.Add(btnXoa);
            this.Controls.Add(btnLuu);
            this.Controls.Add(btnTaiLai);
            this.Controls.Add(lblGhiChu);
            this.Controls.Add(dgvLoai);
        }

        public void LoadData()
        {
            dtLoaiSuCo = bus.GetBangLoaiSuCo();
            dgvLoai.DataSource = dtLoaiSuCo;

            if (dgvLoai.Columns["MaLoai"] != null)
            {
                dgvLoai.Columns["MaLoai"].HeaderText = "Mã Loại";
                dgvLoai.Columns["MaLoai"].ReadOnly = true;
                dgvLoai.Columns["MaLoai"].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                dgvLoai.Columns["MaLoai"].Width = 110;
            }

            if (dgvLoai.Columns["TenLoai"] != null)
            {
                dgvLoai.Columns["TenLoai"].HeaderText = "Tên Loại Sự Cố";
            }
        }

        // 1. Nút THÊM
        private void BtnThem_Click(object sender, EventArgs e)
        {
            string tenMoi = txtTenLoai.Text.Trim();
            if (string.IsNullOrWhiteSpace(tenMoi))
            {
                MessageBox.Show(
                    "Vui lòng nhập tên loại sự cố cần thêm!",
                    "Cảnh báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtTenLoai.Focus();
                return;
            }

            try
            {
                DataRow row = dtLoaiSuCo.NewRow();
                row["TenLoai"] = tenMoi;
                dtLoaiSuCo.Rows.Add(row);

                bus.LuuBangLoaiSuCo(dtLoaiSuCo);
                MessageBox.Show(
                    "Thêm loại sự cố mới thành công!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                txtTenLoai.Clear();
                txtTenLoai.Focus();
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể thêm loại sự cố: " + ex.Message,
                    "Cảnh báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                LoadData();
            }
        }

        // 2. Nút XÓA
        private void BtnXoa_Click(object sender, EventArgs e)
        {
            if (dgvLoai.CurrentRow == null || dgvLoai.CurrentRow.DataBoundItem == null)
            {
                MessageBox.Show(
                    "Vui lòng chọn một loại sự cố cần xóa!",
                    "Cảnh báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            DataRowView drv = (DataRowView)dgvLoai.CurrentRow.DataBoundItem;
            string tenLoai = drv["TenLoai"].ToString();

            DialogResult confirm = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa loại sự cố \"{tenLoai}\" không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return;

            try
            {
                drv.Row.Delete();
                bus.LuuBangLoaiSuCo(dtLoaiSuCo);
                MessageBox.Show(
                    "Đã xóa loại sự cố thành công!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                LoadData();
            }
            catch
            {
                MessageBox.Show(
                    "Không thể xóa loại sự cố này vì đang có phiếu yêu cầu sử dụng!",
                    "Cảnh báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                LoadData();
            }
        }

        // 3. Nút LƯU SỬA TRÊN BẢNG
        private void BtnLuu_Click(object sender, EventArgs e)
        {
            this.Validate();
            dgvLoai.EndEdit();

            foreach (DataRow row in dtLoaiSuCo.Rows)
            {
                if (row.RowState != DataRowState.Deleted && string.IsNullOrWhiteSpace(row["TenLoai"]?.ToString()))
                {
                    MessageBox.Show(
                        "Tên loại sự cố không được để trống!",
                        "Cảnh báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }
            }

            try
            {
                bus.LuuBangLoaiSuCo(dtLoaiSuCo);
                MessageBox.Show(
                    "Đã lưu chỉnh sửa xuống CSDL thành công!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi khi lưu dữ liệu: " + ex.Message,
                    "Cảnh báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                LoadData();
            }
        }
    }
}