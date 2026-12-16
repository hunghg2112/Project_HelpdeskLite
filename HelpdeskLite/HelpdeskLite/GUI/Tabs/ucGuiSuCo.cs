using System;
using System.Drawing;
using System.Windows.Forms;
using HelpdeskLite.BUS;
using HelpdeskLite.DTO;

namespace HelpdeskLite.GUI.Tabs
{
    public class ucGuiSuCo : UserControl
    {
        private TicketBUS bus = new TicketBUS();
        private NguoiDungDTO currentUser;

        private TextBox txtTieuDe, txtMoTa;
        private ComboBox cboLoai, cboUuTien;
        private Button btnGui;
        private DataGridView dgvDanhSach;

        public ucGuiSuCo(NguoiDungDTO user)
        {
            this.currentUser = user;
            TaoGiaoDien();
            LoadData();
        }

        private void TaoGiaoDien()
        {
            // Khai báo kích thước chuẩn của khung để tính chính xác lề khi giãn màn hình
            this.Size = new Size(1025, 570);

            // Bên trái: Nhập thông tin
            Label lbl1 = new Label { Text = "Tiêu đề sự cố:", Location = new Point(20, 25), AutoSize = true };
            txtTieuDe = new TextBox { Location = new Point(20, 50), Width = 300 };

            Label lbl2 = new Label { Text = "Loại sự cố:", Location = new Point(20, 90), AutoSize = true };
            cboLoai = new ComboBox { Location = new Point(20, 115), Width = 300, DropDownStyle = ComboBoxStyle.DropDownList };

            Label lbl3 = new Label { Text = "Mức độ ưu tiên:", Location = new Point(20, 155), AutoSize = true };
            cboUuTien = new ComboBox { Location = new Point(20, 180), Width = 300, DropDownStyle = ComboBoxStyle.DropDownList };
            cboUuTien.Items.AddRange(new string[] { "Cao", "Trung bình", "Thấp" });
            cboUuTien.SelectedIndex = 1;

            Label lbl4 = new Label { Text = "Mô tả chi tiết:", Location = new Point(20, 220), AutoSize = true };
            txtMoTa = new TextBox { Location = new Point(20, 245), Width = 300, Height = 120, Multiline = true };

            btnGui = new Button { Text = "Gửi Yêu Cầu", Location = new Point(20, 385), Width = 300, Height = 40, BackColor = Color.LightGreen };
            btnGui.Click += BtnGui_Click;

            // Bên phải: Bảng danh sách phiếu (neo 4 cạnh để tự giãn kín màn hình)
            dgvDanhSach = new DataGridView
            {
                Location = new Point(350, 25),
                Size = new Size(650, 520),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };

            this.Controls.Add(lbl1); this.Controls.Add(txtTieuDe);
            this.Controls.Add(lbl2); this.Controls.Add(cboLoai);
            this.Controls.Add(lbl3); this.Controls.Add(cboUuTien);
            this.Controls.Add(lbl4); this.Controls.Add(txtMoTa);
            this.Controls.Add(btnGui);
            this.Controls.Add(dgvDanhSach);
        }

        public void LoadData()
        {
            cboLoai.DataSource = bus.GetDanhSachLoaiSuCo();
            cboLoai.DisplayMember = "TenLoai";
            cboLoai.ValueMember = "MaLoai";

            dgvDanhSach.DataSource = bus.TimKiemSuCo("", "Tất cả");
        }

        private void BtnGui_Click(object sender, EventArgs e)
        {
            YeuCauHoTroDTO tc = new YeuCauHoTroDTO
            {
                TieuDe = txtTieuDe.Text.Trim(),
                MoTa = txtMoTa.Text.Trim(),
                MaLoai = Convert.ToInt32(cboLoai.SelectedValue),
                NguoiGuiID = currentUser.MaND,
                MucDoUuTien = cboUuTien.SelectedItem.ToString()
            };

            if (bus.GuiYeuCau(tc, out string thongBao))
            {
                MessageBox.Show(thongBao, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtTieuDe.Clear();
                txtMoTa.Clear();
                txtTieuDe.Focus();
                LoadData();
            }
            else
            {
                MessageBox.Show(thongBao, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTieuDe.Focus();
            }
        }
    }
}