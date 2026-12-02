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
            Label lbl1 = new Label { Text = "Tiêu đề:", Location = new Point(20, 25), AutoSize = true };
            txtTimKiem = new TextBox { Location = new Point(85, 22), Width = 250 };

            Label lbl2 = new Label { Text = "Trạng thái:", Location = new Point(360, 25), AutoSize = true };
            cboTrangThai = new ComboBox { Location = new Point(440, 22), Width = 180, DropDownStyle = ComboBoxStyle.DropDownList };
            cboTrangThai.Items.AddRange(new string[] { "Tất cả", "Mới tiếp nhận", "Đang xử lý", "Hoàn thành" });
            cboTrangThai.SelectedIndex = 0;

            btnTim = new Button { Text = "Tìm kiếm", Location = new Point(640, 20), Width = 120, Height = 30, BackColor = Color.LightSkyBlue };
            btnTim.Click += BtnTim_Click;

            dgvKetQua = new DataGridView
            {
                Location = new Point(20, 65),
                Size = new Size(980, 480),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            this.Controls.Add(lbl1); this.Controls.Add(txtTimKiem);
            this.Controls.Add(lbl2); this.Controls.Add(cboTrangThai);
            this.Controls.Add(btnTim);
            this.Controls.Add(dgvKetQua);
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