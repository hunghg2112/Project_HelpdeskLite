using System.Data;
using HelpdeskLite.DAL;
using HelpdeskLite.DTO;

namespace HelpdeskLite.BUS
{
    public class QuanTriBUS
    {
        private QuanTriDAL dal = new QuanTriDAL();

        public DataTable GetBangLoaiSuCo() => dal.GetBangLoaiSuCo();
        public void LuuBangLoaiSuCo(DataTable dt) => dal.LuuBangLoaiSuCo(dt);

        public int DemSoPhieu(string trangThai) => dal.DemSoPhieu(trangThai);
        public DataTable ThongKeTheoLoai() => dal.ThongKeTheoLoai();

        public DataTable GetDanhSachNguoiDung() => dal.GetDanhSachNguoiDung();

        public bool ThemTaiKhoan(NguoiDungDTO nd, out string thongBao)
        {
            if (string.IsNullOrWhiteSpace(nd.HoTen) || string.IsNullOrWhiteSpace(nd.TenDangNhap) || string.IsNullOrWhiteSpace(nd.MatKhau))
            {
                thongBao = "Vui lòng nhập đầy đủ Họ tên, Tài khoản và Mật khẩu!";
                return false;
            }
            try
            {
                dal.ThemNguoiDung(nd);
                thongBao = "Thêm tài khoản thành công!";
                return true;
            }
            catch
            {
                thongBao = "Tên đăng nhập đã tồn tại!";
                return false;
            }
        }

        public bool XoaTaiKhoan(int maND) => dal.XoaNguoiDung(maND);
    }
}