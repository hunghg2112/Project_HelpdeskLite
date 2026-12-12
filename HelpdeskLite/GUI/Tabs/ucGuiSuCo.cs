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

            // Bên trái: Nhập thông tin
            Label lbl1 = new Label { Text = "Tiêu đề sự cố:", Location = new Point(10, 15), AutoSize = true };
            txtTieuDe = new TextBox { Location = new Point(10, 40), Width = 300 };

            Label lbl2 = new Label { Text = "Loại sự cố:", Location = new Point(10, 80), AutoSize = true };
            cboLoai = new ComboBox { Location = new Point(10, 105), Width = 300, DropDownStyle = ComboBoxStyle.DropDownList };

            Label lbl3 = new Label { Text = "Mức độ ưu tiên:", Location = new Point(10, 145), AutoSize = true };
            cboUuTien = new ComboBox { Location = new Point(10, 170), Width = 300, DropDownStyle = ComboBoxStyle.DropDownList };
            cboUuTien.Items.AddRange(new string[] { "Cao", "Trung bình", "Thấp" });
            cboUuTien.SelectedIndex = 1;

            Label lbl4 = new Label { Text = "Mô tả chi tiết:", Location = new Point(10, 210), AutoSize = true };
            txtMoTa = new TextBox { Location = new Point(10, 235), Width = 300, Height = 120, Multiline = true };

            btnGui = new Button { Text = "Gửi Yêu Cầu", Location = new Point(10, 375), Width = 300, Height = 40, BackColor = Color.LightGreen };
            btnGui.Click += BtnGui_Click;

            pnlLeft.Controls.AddRange(new Control[] { lbl1, txtTieuDe, lbl2, cboLoai, lbl3, cboUuTien, lbl4, txtMoTa, btnGui });

            // Bên phải: Bảng danh sách phiếu
            dgvDanhSach = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            layout.Controls.Add(pnlLeft, 0, 0);
            layout.Controls.Add(dgvDanhSach, 1, 0);
            this.Controls.Add(layout);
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
                MessageBox.Show(thongBao);
                txtTieuDe.Clear();
                txtMoTa.Clear();
                LoadData();
            }
            else
            {
                MessageBox.Show(thongBao);
            }
        }
    }
}