using System;
using System.Data;
using System.Data.SqlClient;

namespace HelpdeskLite.DAL
{
    public class ThongKeDAL : DatabaseAccess
    {
        // Đếm tổng số phiếu theo từng trạng thái
        public int DemSoPhieu(string trangThai = "")
        {
            string sql = "SELECT COUNT(*) FROM YeuCauHoTro";
            if (!string.IsNullOrEmpty(trangThai))
                sql += " WHERE TrangThai = @TrangThai";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(sql, conn);
                if (!string.IsNullOrEmpty(trangThai))
                    cmd.Parameters.AddWithValue("@TrangThai", trangThai);
                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        // Thống kê số lượng sự cố theo từng Loại sự cố (LEFT JOIN để hiển thị cả loại chưa có phiếu)
        public DataTable ThongKeTheoLoai()
        {
            string sql = @"SELECT l.MaLoai AS [Mã Loại], 
                                  l.TenLoai AS [Loại Sự Cố], 
                                  COUNT(yc.MaTicket) AS [Tổng Số Phiếu],
                                  SUM(CASE WHEN yc.TrangThai = N'Hoàn thành' THEN 1 ELSE 0 END) AS [Đã Hoàn Thành],
                                  SUM(CASE WHEN yc.TrangThai <> N'Hoàn thành' THEN 1 ELSE 0 END) AS [Chưa Hoàn Thành]
                           FROM LoaiSuCo l
                           LEFT JOIN YeuCauHoTro yc ON l.MaLoai = yc.MaLoai
                           GROUP BY l.MaLoai, l.TenLoai
                           ORDER BY [Tổng Số Phiếu] DESC";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // Thống kê số lượng phiếu theo Mức độ ưu tiên
        public DataTable ThongKeTheoUuTien()
        {
            string sql = @"SELECT MucDoUuTien AS [Mức Độ Ưu Tiên], 
                                  COUNT(*) AS [Số Lượng Phiếu]
                           FROM YeuCauHoTro
                           GROUP BY MucDoUuTien";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
    }
}