using System;
using System.Drawing;
using System.Windows.Forms;
using HelpdeskLite.BUS;

namespace HelpdeskLite.GUI.Tabs
{
    public class ucThongKe : UserControl
    {
        private ThongKeBUS bus = new ThongKeBUS();
        private Label lblTongSo, lblMoiTiepNhan, lblDangXuLy, lblHoanThanh;
        private DataGridView dgvTheoLoai, dgvTheoUuTien;

        public ucThongKe()
        {
            TaoGiaoDien();
            LoadData();
        }

        private Panel TaoTheThongKe(string tieuDe, Color mauNen, int x, out Label lblGiaTri)
        {
            Panel pnl = new Panel { Location = new Point(x, 20), Size = new Size(230, 95), BackColor = mauNen, BorderStyle = BorderStyle.FixedSingle };
            Label lblTitle = new Label { Text = tieuDe, Location = new Point(10, 12), AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            lblGiaTri = new Label { Text = "0", Location = new Point(10, 42), AutoSize = true, Font = new Font("Segoe UI", 20, FontStyle.Bold) };
            pnl.Controls.Add(lblTitle);
            pnl.Controls.Add(lblGiaTri);
            return pnl;
        }

        private void TaoGiaoDien()
        {
            // Chia bố cục chính thành 2 hàng: Hàng 1 (120px) cho 4 thẻ, Hàng 2 (100%) cho 2 bảng
            TableLayoutPanel mainLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 2,
                ColumnCount = 1,
                Padding = new Padding(15)
            };
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 120F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // Hàng 1: 4 thẻ chia đều 25% chiều ngang mỗi thẻ
            TableLayoutPanel topCards = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 1,
                ColumnCount = 4
            };
            for (int i = 0; i < 4; i++)
                topCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));

            topCards.Controls.Add(TaoTheThongKe("TỔNG SỐ PHIẾU", Color.LightSkyBlue, out lblTongSo), 0, 0);
            topCards.Controls.Add(TaoTheThongKe("MỚI TIẾP NHẬN", Color.MistyRose, out lblMoiTiepNhan), 1, 0);
            topCards.Controls.Add(TaoTheThongKe("ĐANG XỬ LÝ", Color.Khaki, out lblDangXuLy), 2, 0);
            topCards.Controls.Add(TaoTheThongKe("ĐÃ HOÀN THÀNH", Color.LightGreen, out lblHoanThanh), 3, 0);

            // Hàng 2: 2 bảng chia tỷ lệ 60% - 40% chiều ngang
            TableLayoutPanel bottomGrids = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 2,
                ColumnCount = 2,
                Padding = new Padding(0, 10, 0, 0)
            };
            bottomGrids.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            bottomGrids.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            bottomGrids.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            bottomGrids.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));

            Label lblBang1 = new Label { Text = "THỐNG KÊ THEO LOẠI SỰ CỐ", Dock = DockStyle.Fill, Font = new Font("Segoe UI", 10, FontStyle.Bold), TextAlign = ContentAlignment.BottomLeft };
            Label lblBang2 = new Label { Text = "THỐNG KÊ THEO MỨC ĐỘ ƯU TIÊN", Dock = DockStyle.Fill, Font = new Font("Segoe UI", 10, FontStyle.Bold), TextAlign = ContentAlignment.BottomLeft };

            dgvTheoLoai = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            dgvTheoUuTien = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            bottomGrids.Controls.Add(lblBang1, 0, 0);
            bottomGrids.Controls.Add(lblBang2, 1, 0);
            bottomGrids.Controls.Add(dgvTheoLoai, 0, 1);
            bottomGrids.Controls.Add(dgvTheoUuTien, 1, 1);

            mainLayout.Controls.Add(topCards, 0, 0);
            mainLayout.Controls.Add(bottomGrids, 0, 1);
            this.Controls.Add(mainLayout);
        }

        private Panel TaoTheThongKe(string tieuDe, Color mauNen, out Label lblGiaTri)
        {
            Panel pnl = new Panel { Dock = DockStyle.Fill, Margin = new Padding(5), BackColor = mauNen, BorderStyle = BorderStyle.FixedSingle };
            Label lblTitle = new Label { Text = tieuDe, Location = new Point(12, 12), AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            lblGiaTri = new Label { Text = "0", Location = new Point(12, 42), AutoSize = true, Font = new Font("Segoe UI", 20, FontStyle.Bold) };
            pnl.Controls.Add(lblTitle);
            pnl.Controls.Add(lblGiaTri);
            return pnl;
        }

        public void LoadData()
        {
            lblTongSo.Text = bus.DemTongPhieu().ToString();
            lblMoiTiepNhan.Text = bus.DemMoiTiepNhan().ToString();
            lblDangXuLy.Text = bus.DemDangXuLy().ToString();
            lblHoanThanh.Text = bus.DemHoanThanh().ToString();

            dgvTheoLoai.DataSource = bus.ThongKeTheoLoai();
            dgvTheoUuTien.DataSource = bus.ThongKeTheoUuTien();
        }
    }
}