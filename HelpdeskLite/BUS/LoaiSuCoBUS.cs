using System.Data;
using HelpdeskLite.DAL;
using HelpdeskLite.DTO;

namespace HelpdeskLite.BUS
{
    public class LoaiSuCoBUS
    {
        private LoaiSuCoDAL dal = new LoaiSuCoDAL();

        public DataTable GetAll() => dal.GetAll();

        public bool Them(string tenLoai, out string thongBao)
        {
            if (string.IsNullOrWhiteSpace(tenLoai))
            {
                thongBao = "Vui lòng nhập tên loại sự cố!";
                return false;
            }
            if (dal.Them(new LoaiSuCoDTO { TenLoai = tenLoai.Trim() }))
            {
                thongBao = "Thêm loại sự cố thành công!";
                return true;
            }
            thongBao = "Thêm thất bại!";
            return false;
        }

        public bool Sua(int maLoai, string tenLoai, out string thongBao)
        {
            if (maLoai <= 0)
            {
                thongBao = "Vui lòng chọn loại sự cố cần sửa!";
                return false;
            }
            if (string.IsNullOrWhiteSpace(tenLoai))
            {
                thongBao = "Tên loại sự cố không được để trống!";
                return false;
            }
            if (dal.Sua(new LoaiSuCoDTO { MaLoai = maLoai, TenLoai = tenLoai.Trim() }))
            {
                thongBao = "Cập nhật loại sự cố thành công!";
                return true;
            }
            thongBao = "Cập nhật thất bại!";
            return false;
        }

        public bool Xoa(int maLoai, out string thongBao)
        {
            if (maLoai <= 0)
            {
                thongBao = "Vui lòng chọn loại sự cố cần xóa!";
                return false;
            }
            if (dal.DangDuocSuDung(maLoai))
            {
                thongBao = "Không thể xóa! Loại sự cố này đang có phiếu yêu cầu sử dụng.";
                return false;
            }
            if (dal.Xoa(maLoai))
            {
                thongBao = "Xóa loại sự cố thành công!";
                return true;
            }
            thongBao = "Xóa thất bại!";
            return false;
        }
    }
}