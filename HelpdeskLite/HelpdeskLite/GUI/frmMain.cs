// File: GUI/frmMain.cs
using System;
using System.Drawing;
using System.Windows.Forms;
using HelpdeskLite.DTO;
using HelpdeskLite.GUI.Tabs;

namespace HelpdeskLite.GUI
{
    public class frmMain : Form
    {
        private NguoiDungDTO currentUser;
        private TabControl tabControl;
        private ucGuiSuCo tab1;
        private ucDanhSachTicket tab2;
        private ucXuLyKyThuat tab3;

        public frmMain(NguoiDungDTO user)
        {
            this.currentUser = user;
            this.Text = "Hệ thống Quản lý Sự cố CNTT - Xin chào: " + user.HoTen;
            this.Size = new Size(1050, 650);
            this.StartPosition = FormStartPosition.CenterScreen;

            tabControl = new TabControl { Dock = DockStyle.Fill };

            // 3 Tab của Người 1
            TabPage tp1 = new TabPage("1. Gửi Yêu Cầu");
            tab1 = new ucGuiSuCo(currentUser) { Dock = DockStyle.Fill };
            tp1.Controls.Add(tab1);

            TabPage tp2 = new TabPage("2. Tra Cứu Phiếu");
            tab2 = new ucDanhSachTicket() { Dock = DockStyle.Fill };
            tp2.Controls.Add(tab2);

            TabPage tp3 = new TabPage("3. Xử Lý Sự Cố");
            tab3 = new ucXuLyKyThuat() { Dock = DockStyle.Fill };
            tp3.Controls.Add(tab3);

            // 3 Tab chờ của Người 2
            TabPage tp4 = new TabPage("4. Loại Sự Cố");
            tp4.Controls.Add(new Label { Text = "Tab 4 - Người 2 làm", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter });

            TabPage tp5 = new TabPage("5. Thống Kê");
            tp5.Controls.Add(new Label { Text = "Tab 5 - Người 2 làm", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter });

            TabPage tp6 = new TabPage("6. Tài Khoản");
            tp6.Controls.Add(new Label { Text = "Tab 6 - Người 2 làm", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter });

            tabControl.TabPages.AddRange(new TabPage[] { tp1, tp2, tp3, tp4, tp5, tp6 });
            tabControl.SelectedIndexChanged += TabControl_SelectedIndexChanged;

            this.Controls.Add(tabControl);
        }

        private void TabControl_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabControl.SelectedIndex == 0) tab1.LoadData();
            if (tabControl.SelectedIndex == 1) tab2.LoadData();
            if (tabControl.SelectedIndex == 2) tab3.LoadData();
        }
    }
}