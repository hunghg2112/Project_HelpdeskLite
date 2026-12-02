using System;

namespace HelpdeskLite.DTO
{
    public class NguoiDungDTO
    {
        public int MaND { get; set; }
        public string HoTen { get; set; }
        public string TenDangNhap { get; set; }
        public string MatKhau { get; set; }
        public string VaiTro { get; set; }
    }

    public class LoaiSuCoDTO
    {
        public int MaLoai { get; set; }
        public string TenLoai { get; set; }
    }

    public class YeuCauHoTroDTO
    {
        public int MaTicket { get; set; }
        public string TieuDe { get; set; }
        public string MoTa { get; set; }
        public int MaLoai { get; set; }
        public int NguoiGuiID { get; set; }
        public string MucDoUuTien { get; set; }
        public string TrangThai { get; set; }
    }
}