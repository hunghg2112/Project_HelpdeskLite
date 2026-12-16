using System;
using System.Data;
using System.Data.SqlClient;
using HelpdeskLite.DTO;

namespace HelpdeskLite.DAL
{
    public class QuanTriDAL : DatabaseAccess
    {
        // TAB 4: Mô hình ngắt kết nối (SqlDataAdapter + DataTable + SqlCommandBuilder)
        public DataTable GetBangLoaiSuCo()
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT MaLoai, TenLoai FROM LoaiSuCo", connectionString);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public void LuuBangLoaiSuCo(DataTable dt)
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT MaLoai, TenLoai FROM LoaiSuCo", connectionString);
            SqlCommandBuilder builder = new SqlCommandBuilder(da);
            da.Update(dt);
        }

        // TAB 5: Đếm số lượng bằng ExecuteScalar
        public int DemSoPhieu(string trangThai)
        {
            string sql = trangThai == "Tất cả"
                ? "SELECT COUNT(*) FROM YeuCauHoTro"
                : "SELECT COUNT(*) FROM YeuCauHoTro WHERE TrangThai = @TrangThai";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(sql, conn);
                if (trangThai != "Tất cả")
                    cmd.Parameters.AddWithValue("@TrangThai", trangThai);
                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public DataTable ThongKeTheoLoai()
        {
            string sql = @"SELECT l.TenLoai AS [Loại sự cố], COUNT(yc.MaTicket) AS [Số lượng phiếu]
                           FROM LoaiSuCo l
                           LEFT JOIN YeuCauHoTro yc ON l.MaLoai = yc.MaLoai
                           GROUP BY l.TenLoai";
            SqlDataAdapter da = new SqlDataAdapter(sql, connectionString);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        // TAB 6: Quản lý tài khoản dùng SqlParameter
        public DataTable GetDanhSachNguoiDung()
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT MaND AS [Mã], HoTen AS [Họ tên], TenDangNhap AS [Tài khoản], MatKhau AS [Mật khẩu], VaiTro AS [Vai trò] FROM NguoiDung", connectionString);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public bool ThemNguoiDung(NguoiDungDTO nd)
        {
            string sql = "INSERT INTO NguoiDung (HoTen, TenDangNhap, MatKhau, VaiTro) VALUES (@HoTen, @User, @Pass, @VaiTro)";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@HoTen", nd.HoTen);
                cmd.Parameters.AddWithValue("@User", nd.TenDangNhap);
                cmd.Parameters.AddWithValue("@Pass", nd.MatKhau);
                cmd.Parameters.AddWithValue("@VaiTro", nd.VaiTro);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool XoaNguoiDung(int maND)
        {
            string sql = "DELETE FROM NguoiDung WHERE MaND = @MaND";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaND", maND);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}