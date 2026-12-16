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
        private TabPage tp1, tp2, tp3, tp4, tp5, tp6;
        private ucGuiSuCo tab1;
        private ucDanhSachTicket tab2;
        private ucXuLyKyThuat tab3;
        private ucLoaiSuCo tab4;
        private ucThongKe tab5;
        private ucTaiKhoan tab6;

        public frmMain(NguoiDungDTO user)
        {
            this.currentUser = user;
            this.Text = "Hệ thống Quản lý Sự cố CNTT - Xin chào: " + user.HoTen + " (" + user.VaiTro + ")";
            this.Size = new Size(1050, 650);
            this.StartPosition = FormStartPosition.CenterScreen;

            tabControl = new TabControl { Dock = DockStyle.Fill };

            // Khởi tạo 6 Tab
            tp1 = new TabPage("1. Gửi Yêu Cầu");
            tab1 = new ucGuiSuCo(currentUser) { Dock = DockStyle.Fill };
            tp1.Controls.Add(tab1);

            tp2 = new TabPage("2. Tra Cứu Phiếu");
            tab2 = new ucDanhSachTicket() { Dock = DockStyle.Fill };
            tp2.Controls.Add(tab2);

            tp3 = new TabPage("3. Xử Lý Sự Cố");
            tab3 = new ucXuLyKyThuat() { Dock = DockStyle.Fill };
            tp3.Controls.Add(tab3);

            tp4 = new TabPage("4. Loại Sự Cố");
            tab4 = new ucLoaiSuCo() { Dock = DockStyle.Fill };
            tp4.Controls.Add(tab4);

            tp5 = new TabPage("5. Thống Kê");
            tab5 = new ucThongKe() { Dock = DockStyle.Fill };
            tp5.Controls.Add(tab5);

            tp6 = new TabPage("6. Tài Khoản");
            tab6 = new ucTaiKhoan() { Dock = DockStyle.Fill };
            tp6.Controls.Add(tab6);

            tabControl.TabPages.AddRange(new TabPage[] { tp1, tp2, tp3, tp4, tp5, tp6 });

            // Phân quyền hiển thị Tab theo từng vai trò
            string role = user.VaiTro.Trim();
            if (role == "NhanVien")
            {
                tabControl.TabPages.Remove(tp3);
                tabControl.TabPages.Remove(tp4);
                tabControl.TabPages.Remove(tp5);
                tabControl.TabPages.Remove(tp6);
            }
            else if (role == "IT")
            {
                tabControl.TabPages.Remove(tp1);
                tabControl.TabPages.Remove(tp4);
                tabControl.TabPages.Remove(tp6);
            }
            

            tabControl.SelectedIndexChanged += TabControl_SelectedIndexChanged;
            this.Controls.Add(tabControl);
        }

        private void TabControl_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabControl.SelectedTab == tp1) tab1.LoadData();
            else if (tabControl.SelectedTab == tp2) tab2.LoadData();
            else if (tabControl.SelectedTab == tp3) tab3.LoadData();
            else if (tabControl.SelectedTab == tp4) tab4.LoadData();
            else if (tabControl.SelectedTab == tp5) tab5.LoadData();
            else if (tabControl.SelectedTab == tp6) tab6.LoadData();
        }
    }
}