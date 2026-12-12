using System;
using System.Data;
using System.Data.SqlClient;
using HelpdeskLite.DTO;

namespace HelpdeskLite.DAL
{
    public class LoaiSuCoDAL : DatabaseAccess
    {
        public DataTable GetAll()
        {
            string sql = "SELECT MaLoai AS [Mã Loại], TenLoai AS [Tên Loại Sự Cố] FROM LoaiSuCo ORDER BY MaLoai ASC";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public bool Them(LoaiSuCoDTO loai)
        {
            string sql = "INSERT INTO LoaiSuCo (TenLoai) VALUES (@TenLoai)";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@TenLoai", loai.TenLoai);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Sua(LoaiSuCoDTO loai)
        {
            string sql = "UPDATE LoaiSuCo SET TenLoai = @TenLoai WHERE MaLoai = @MaLoai";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@TenLoai", loai.TenLoai);
                cmd.Parameters.AddWithValue("@MaLoai", loai.MaLoai);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // Kiểm tra ràng buộc khóa ngoại trước khi xóa
        public bool DangDuocSuDung(int maLoai)
        {
            string sql = "SELECT COUNT(*) FROM YeuCauHoTro WHERE MaLoai = @MaLoai";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaLoai", maLoai);
                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        public bool Xoa(int maLoai)
        {
            string sql = "DELETE FROM LoaiSuCo WHERE MaLoai = @MaLoai";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaLoai", maLoai);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}