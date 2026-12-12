using System;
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
        private Button btnTim;
        private DataGridView dgvKetQua;

        public ucDanhSachTicket()
        {
            TaoGiaoDien();
            LoadData();
        }

        private void TaoGiaoDien()
        {
            // Chia bố cục 2 hàng: Hàng 1 cố định 55px cho thanh tìm kiếm, Hàng 2 giãn 100% cho bảng
            TableLayoutPanel layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                Padding = new Padding(10)
            };
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 55F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            Panel pnlTop = new Panel { Dock = DockStyle.Fill };

            Label lbl1 = new Label { Text = "Tiêu đề:", Location = new Point(5, 13), AutoSize = true };
            txtTimKiem = new TextBox { Location = new Point(70, 10), Width = 250 };

            Label lbl2 = new Label { Text = "Trạng thái:", Location = new Point(345, 13), AutoSize = true };
            cboTrangThai = new ComboBox { Location = new Point(425, 10), Width = 180, DropDownStyle = ComboBoxStyle.DropDownList };
            cboTrangThai.Items.AddRange(new string[] { "Tất cả", "Mới tiếp nhận", "Đang xử lý", "Hoàn thành" });
            cboTrangThai.SelectedIndex = 0;

            btnTim = new Button { Text = "Tìm kiếm", Location = new Point(625, 8), Width = 120, Height = 30, BackColor = Color.LightSkyBlue };
            btnTim.Click += BtnTim_Click;

            pnlTop.Controls.AddRange(new Control[] { lbl1, txtTimKiem, lbl2, cboTrangThai, btnTim });

            dgvKetQua = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            layout.Controls.Add(pnlTop, 0, 0);
            layout.Controls.Add(dgvKetQua, 0, 1);
            this.Controls.Add(layout);
        }

        public void LoadData()
        {
            dgvKetQua.DataSource = bus.TimKiemSuCo(txtTimKiem.Text.Trim(), cboTrangThai.SelectedItem.ToString());
        }

        private void BtnTim_Click(object sender, EventArgs e)
        {
            LoadData();
        }
    }
}