using System.Data;
using HelpdeskLite.DAL;
using HelpdeskLite.DTO;

namespace HelpdeskLite.BUS
{
    public class TicketBUS
    {
        private TicketDAL dal = new TicketDAL();

        public DataTable GetDanhSachLoaiSuCo()
        {
            return dal.GetDanhSachLoaiSuCo();
        }

        public bool GuiYeuCau(YeuCauHoTroDTO tc, out string thongBao)
        {
            if (string.IsNullOrWhiteSpace(tc.TieuDe))
            {
                thongBao = "Vui lòng nhập tiêu đề sự cố!";
                return false;
            }
            if (dal.ThemSuCo(tc))
            {
                thongBao = "Gửi yêu cầu thành công!";
                return true;
            }
            thongBao = "Lỗi kết nối CSDL!";
            return false;
        }

        public DataTable TimKiemSuCo(string tuKhoa, string trangThai)
        {
            return dal.TimKiemSuCo(tuKhoa, trangThai);
        }

        public bool XuLySuCo(int maTicket, string trangThaiMoi)
        {
            return dal.CapNhatTrangThai(maTicket, trangThaiMoi);
        }
        public bool XoaSuCo(int maTicket)
        {
            return dal.XoaTicket(maTicket);
        }
    }
}