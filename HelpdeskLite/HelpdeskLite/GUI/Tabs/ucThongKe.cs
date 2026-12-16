using System;
using System.Drawing;
using System.Windows.Forms;
using HelpdeskLite.BUS;

namespace HelpdeskLite.GUI.Tabs
{
    public class ucThongKe : UserControl
    {
        private QuanTriBUS bus = new QuanTriBUS();
        private Label lblTong, lblMoi, lblDangXuLy, lblHoanThanh;
        private DataGridView dgvThongKe;

        public ucThongKe()
        {
            this.Size = new Size(1025, 570);
            lblTong = TaoTheThongKe("Tổng số phiếu: 0", 20, Color.LightSkyBlue);
            lblMoi = TaoTheThongKe("Mới tiếp nhận: 0", 265, Color.MistyRose);
            lblDangXuLy = TaoTheThongKe("Đang xử lý: 0", 510, Color.Khaki);
            lblHoanThanh = TaoTheThongKe("Hoàn thành: 0", 755, Color.LightGreen);

            dgvThongKe = new DataGridView
            {
                Location = new Point(20, 120),
                Size = new Size(980, 430),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };

            this.Controls.Add(lblTong);
            this.Controls.Add(lblMoi);
            this.Controls.Add(lblDangXuLy);
            this.Controls.Add(lblHoanThanh);
            this.Controls.Add(dgvThongKe);

            LoadData();
        }

        private Label TaoTheThongKe(string text, int x, Color mauNen)
        {
            return new Label
            {
                Text = text,
                Location = new Point(x, 25),
                Size = new Size(230, 70),
                BackColor = mauNen,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                BorderStyle = BorderStyle.FixedSingle
            };
        }

        public void LoadData()
        {
            lblTong.Text = "Tổng số phiếu: " + bus.DemSoPhieu("Tất cả");
            lblMoi.Text = "Mới tiếp nhận: " + bus.DemSoPhieu("Mới tiếp nhận");
            lblDangXuLy.Text = "Đang xử lý: " + bus.DemSoPhieu("Đang xử lý");
            lblHoanThanh.Text = "Hoàn thành: " + bus.DemSoPhieu("Hoàn thành");

            dgvThongKe.DataSource = bus.ThongKeTheoLoai();
        }
    }
}