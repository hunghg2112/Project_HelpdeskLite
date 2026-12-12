using System.Data;
using HelpdeskLite.DAL;
using HelpdeskLite.DTO;

namespace HelpdeskLite.BUS
{
    public class NguoiDungBUS
    {
        private NguoiDungDAL dal = new NguoiDungDAL();

        public DataTable GetAll() => dal.GetAll();

        public bool Them(NguoiDungDTO nd, out string thongBao)
        {
            if (string.IsNullOrWhiteSpace(nd.HoTen) || string.IsNullOrWhiteSpace(nd.TenDangNhap) || string.IsNullOrWhiteSpace(nd.MatKhau))
            {
                thongBao = "Vui lòng nhập đầy đủ Họ tên, Tên đăng nhập và Mật khẩu!";
                return false;
            }
            if (dal.KiemTraTrungUsername(nd.TenDangNhap))
            {
                thongBao = "Tên đăng nhập đã tồn tại, vui lòng chọn tên khác!";
                return false;
            }
            if (dal.Them(nd))
            {
                thongBao = "Thêm tài khoản thành công!";
                return true;
            }
            thongBao = "Thêm tài khoản thất bại!";
            return false;
        }

        public bool Sua(NguoiDungDTO nd, out string thongBao)
        {
            if (nd.MaND <= 0)
            {
                thongBao = "Vui lòng chọn tài khoản cần sửa!";
                return false;
            }
            if (string.IsNullOrWhiteSpace(nd.HoTen) || string.IsNullOrWhiteSpace(nd.TenDangNhap) || string.IsNullOrWhiteSpace(nd.MatKhau))
            {
                thongBao = "Không được để trống thông tin tài khoản!";
                return false;
            }
            if (dal.KiemTraTrungUsername(nd.TenDangNhap, nd.MaND))
            {
                thongBao = "Tên đăng nhập bị trùng với tài khoản khác!";
                return false;
            }
            if (dal.Sua(nd))
            {
                thongBao = "Cập nhật tài khoản thành công!";
                return true;
            }
            thongBao = "Cập nhật thất bại!";
            return false;
        }

        public bool Xoa(int maND, int maNDHienTai, out string thongBao)
        {
            if (maND <= 0)
            {
                thongBao = "Vui lòng chọn tài khoản cần xóa!";
                return false;
            }
            if (maND == maNDHienTai)
            {
                thongBao = "Không thể tự xóa tài khoản đang đăng nhập!";
                return false;
            }
            if (dal.DaCoPhieuYeuCau(maND))
            {
                thongBao = "Không thể xóa! Người dùng này đã tạo phiếu yêu cầu trong hệ thống.";
                return false;
            }
            if (dal.Xoa(maND))
            {
                thongBao = "Xóa tài khoản thành công!";
                return true;
            }
            thongBao = "Xóa thất bại!";
            return false;
        }
    }
}