using System;
using System.Data;
using System.Data.SqlClient;
using HelpdeskLite.DTO;

namespace HelpdeskLite.DAL
{
    public class NguoiDungDAL : DatabaseAccess
    {
        public DataTable GetAll()
        {
            string sql = @"SELECT MaND AS [Mã ND], HoTen AS [Họ và Tên], 
                                  TenDangNhap AS [Tên Đăng Nhập], MatKhau AS [Mật Khẩu], VaiTro AS [Vai Trò] 
                           FROM NguoiDung ORDER BY MaND ASC";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public bool KiemTraTrungUsername(string username, int maNDHienTai = 0)
        {
            string sql = "SELECT COUNT(*) FROM NguoiDung WHERE TenDangNhap = @User AND MaND <> @MaND";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@User", username);
                cmd.Parameters.AddWithValue("@MaND", maNDHienTai);
                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        public bool Them(NguoiDungDTO nd)
        {
            string sql = @"INSERT INTO NguoiDung (HoTen, TenDangNhap, MatKhau, VaiTro) 
                           VALUES (@HoTen, @User, @Pass, @VaiTro)";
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

        public bool Sua(NguoiDungDTO nd)
        {
            string sql = @"UPDATE NguoiDung 
                           SET HoTen = @HoTen, TenDangNhap = @User, MatKhau = @Pass, VaiTro = @VaiTro 
                           WHERE MaND = @MaND";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@HoTen", nd.HoTen);
                cmd.Parameters.AddWithValue("@User", nd.TenDangNhap);
                cmd.Parameters.AddWithValue("@Pass", nd.MatKhau);
                cmd.Parameters.AddWithValue("@VaiTro", nd.VaiTro);
                cmd.Parameters.AddWithValue("@MaND", nd.MaND);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool DaCoPhieuYeuCau(int maND)
        {
            string sql = "SELECT COUNT(*) FROM YeuCauHoTro WHERE NguoiGuiID = @MaND";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaND", maND);
                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        public bool Xoa(int maND)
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