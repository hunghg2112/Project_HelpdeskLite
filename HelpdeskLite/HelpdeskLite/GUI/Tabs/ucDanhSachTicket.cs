using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using HelpdeskLite.BUS;

namespace HelpdeskLite.GUI.Tabs
{
    public class ucDanhSachTicket : UserControl
    {
        private TicketBUS bus = new TicketBUS();
        private TextBox txtTimKiem;
        private ComboBox cboTrangThai;
        private Button btnTim, btnLamMoi, btnXoa;
        private DataGridView dgvKetQua;

        public ucDanhSachTicket()
        {
            TaoGiaoDien();
            LoadData();
        }

        private void TaoGiaoDien()
        {
            this.Size = new Size(1025, 570);

            Label lbl1 = new Label { Text = "Tiêu đề:", Location = new Point(20, 25), AutoSize = true };
            txtTimKiem = new TextBox { Location = new Point(85, 22), Width = 250 };
            txtTimKiem.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    TimKiemVaThongBao();
                }
            };

            Label lbl2 = new Label { Text = "Trạng thái:", Location = new Point(360, 25), AutoSize = true };
            cboTrangThai = new ComboBox { Location = new Point(440, 22), Width = 180, DropDownStyle = ComboBoxStyle.DropDownList };
            cboTrangThai.Items.AddRange(new string[] { "Tất cả", "Mới tiếp nhận", "Đang xử lý", "Hoàn thành" });
            cboTrangThai.SelectedIndex = 0;
            cboTrangThai.SelectedIndexChanged += (s, e) => LoadData();

            btnTim = new Button { Text = "Tìm kiếm", Location = new Point(640, 20), Width = 110, Height = 30, BackColor = Color.LightSkyBlue };
            btnTim.Click += (s, e) => TimKiemVaThongBao();

            btnLamMoi = new Button { Text = "Làm mới", Location = new Point(760, 20), Width = 100, Height = 30 };
            btnLamMoi.Click += (s, e) =>
            {
                txtTimKiem.Clear();
                cboTrangThai.SelectedIndex = 0;
                LoadData();
            };

            btnXoa = new Button { Text = "Xóa yêu cầu", Location = new Point(870, 20), Width = 130, Height = 30, BackColor = Color.LightCoral };
            btnXoa.Click += BtnXoa_Click;

            dgvKetQua = new DataGridView
            {
                Location = new Point(20, 65),
                Size = new Size(980, 480),
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };
            dgvKetQua.CellDoubleClick += DgvKetQua_CellDoubleClick;

            this.Controls.Add(lbl1); this.Controls.Add(txtTimKiem);
            this.Controls.Add(lbl2); this.Controls.Add(cboTrangThai);
            this.Controls.Add(btnTim);
            this.Controls.Add(btnLamMoi);
            this.Controls.Add(btnXoa);
            this.Controls.Add(dgvKetQua);
        }

        public void LoadData()
        {
            try
            {
                dgvKetQua.DataSource = bus.TimKiemSuCo(txtTimKiem.Text.Trim(), cboTrangThai.SelectedItem.ToString());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách phiếu: " + ex.Message, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void TimKiemVaThongBao()
        {
            try
            {
                DataTable dt = bus.TimKiemSuCo(txtTimKiem.Text.Trim(), cboTrangThai.SelectedItem.ToString());
                dgvKetQua.DataSource = dt;

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show(
                        "Không tìm thấy phiếu sự cố nào phù hợp với điều kiện lọc!",
                        "Thông báo tìm kiếm",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm kiếm: " + ex.Message, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnXoa_Click(object sender, EventArgs e)
        {
            if (dgvKetQua.CurrentRow == null || dgvKetQua.CurrentRow.Cells["Mã Phiếu"].Value == null)
            {
                MessageBox.Show("Vui lòng chọn một phiếu sự cố cần xóa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int maTicket = Convert.ToInt32(dgvKetQua.CurrentRow.Cells["Mã Phiếu"].Value);
            string tieuDe = dgvKetQua.CurrentRow.Cells["Tiêu đề"].Value?.ToString();

            DialogResult confirm = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa phiếu #{maTicket} - \"{tieuDe}\" không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return;

            try
            {
                if (bus.XoaSuCo(maTicket))
                {
                    MessageBox.Show("Đã xóa phiếu yêu cầu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                }
                else
                {
                    MessageBox.Show("Không thể xóa phiếu yêu cầu này!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa phiếu: " + ex.Message, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void DgvKetQua_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dgvKetQua.Rows[e.RowIndex];

            string ma = row.Cells["Mã Phiếu"].Value?.ToString();
            string tieuDe = row.Cells["Tiêu đề"].Value?.ToString();
            string loai = row.Cells["Loại sự cố"].Value?.ToString();
            string trangThai = row.Cells["Trạng thái"].Value?.ToString();
            string moTa = row.Cells["Mô tả"].Value?.ToString();

            MessageBox.Show(
                $"Mã phiếu: #{ma}\nTiêu đề: {tieuDe}\nLoại sự cố: {loai}\nTrạng thái: {trangThai}\n\nMô tả chi tiết:\n{moTa}",
                "Chi tiết phiếu sự cố",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }
}