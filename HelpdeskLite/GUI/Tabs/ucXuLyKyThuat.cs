using System;
using System.Drawing;
using System.Windows.Forms;
using HelpdeskLite.BUS;

namespace HelpdeskLite.GUI.Tabs
{
    public class ucXuLyKyThuat : UserControl
    {
        private TicketBUS bus = new TicketBUS();
        private DataGridView dgvPhieu;
        private Button btnDangXuLy, btnHoanThanh;

        public ucXuLyKyThuat()
        {
            TaoGiaoDien();
            LoadData();
        }

        private void TaoGiaoDien()
        {
            // Chia bố cục 2 hàng: Hàng 1 cố định 85px cho nút bấm, Hàng 2 giãn 100% cho bảng
            TableLayoutPanel layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                Padding = new Padding(10)
            };
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 85F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            Panel pnlTop = new Panel { Dock = DockStyle.Fill };

            Label lbl = new Label { Text = "Chọn 1 phiếu sự cố bên dưới rồi bấm nút cập nhật trạng thái:", Location = new Point(5, 5), AutoSize = true };

            btnDangXuLy = new Button { Text = "Chuyển sang: Đang xử lý", Location = new Point(5, 32), Width = 200, Height = 35, BackColor = Color.Khaki };
            btnDangXuLy.Click += BtnDangXuLy_Click;

            btnHoanThanh = new Button { Text = "Chuyển sang: Hoàn thành", Location = new Point(225, 32), Width = 200, Height = 35, BackColor = Color.LightGreen };
            btnHoanThanh.Click += BtnHoanThanh_Click;

            pnlTop.Controls.Add(lbl);
            pnlTop.Controls.Add(btnDangXuLy);
            pnlTop.Controls.Add(btnHoanThanh);

            dgvPhieu = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };

            layout.Controls.Add(pnlTop, 0, 0);
            layout.Controls.Add(dgvPhieu, 0, 1);
            this.Controls.Add(layout);
        }

        public void LoadData()
        {
            dgvPhieu.DataSource = bus.TimKiemSuCo("", "Tất cả");
        }

        private void CapNhat(string trangThaiMoi)
        {
            if (dgvPhieu.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn một phiếu sự cố!");
                return;
            }

            int maTicket = Convert.ToInt32(dgvPhieu.CurrentRow.Cells["Mã Phiếu"].Value);
            if (bus.XuLySuCo(maTicket, trangThaiMoi))
            {
                MessageBox.Show("Cập nhật trạng thái thành công!");
                LoadData();
            }
        }

        private void BtnDangXuLy_Click(object sender, EventArgs e)
        {
            CapNhat("Đang xử lý");
        }

        private void BtnHoanThanh_Click(object sender, EventArgs e)
        {
            CapNhat("Hoàn thành");
        }
    }
}