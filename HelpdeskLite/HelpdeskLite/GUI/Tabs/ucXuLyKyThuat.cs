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
            this.Size = new Size(1025, 570);

            Label lbl = new Label { Text = "Chọn 1 phiếu sự cố bên dưới rồi bấm nút cập nhật trạng thái:", Location = new Point(20, 20), AutoSize = true };

            btnDangXuLy = new Button { Text = "Chuyển sang: Đang xử lý", Location = new Point(20, 50), Width = 200, Height = 35, BackColor = Color.Khaki };
            btnDangXuLy.Click += BtnDangXuLy_Click;

            btnHoanThanh = new Button { Text = "Chuyển sang: Hoàn thành", Location = new Point(240, 50), Width = 200, Height = 35, BackColor = Color.LightGreen };
            btnHoanThanh.Click += BtnHoanThanh_Click;

            dgvPhieu = new DataGridView
            {
                Location = new Point(20, 100),
                Size = new Size(980, 450),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };

            this.Controls.Add(lbl);
            this.Controls.Add(btnDangXuLy);
            this.Controls.Add(btnHoanThanh);
            this.Controls.Add(dgvPhieu);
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