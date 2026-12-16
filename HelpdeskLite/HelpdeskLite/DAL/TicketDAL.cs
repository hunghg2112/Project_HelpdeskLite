using System;
using System.Data;
using System.Data.SqlClient;
using HelpdeskLite.DTO;

namespace HelpdeskLite.DAL
{
    public class TicketDAL : DatabaseAccess
    {
        // Lấy danh sách loại sự cố đổ vào ComboBox
        public DataTable GetDanhSachLoaiSuCo()
        {
            string sql = "SELECT MaLoai, TenLoai FROM LoaiSuCo";
            SqlDataAdapter da = new SqlDataAdapter(sql, connectionString);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }
        public bool XoaTicket(int maTicket)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlTransaction tran = conn.BeginTransaction();
                try
                {
                    // 1. Xóa lịch sử xử lý ở bảng con trước để gỡ ràng buộc khóa ngoại
                    string sqlHistory = "DELETE FROM LichSuXuLy WHERE MaTicket = @MaTicket";
                    SqlCommand cmd1 = new SqlCommand(sqlHistory, conn, tran);
                    cmd1.Parameters.AddWithValue("@MaTicket", maTicket);
                    cmd1.ExecuteNonQuery();

                    // 2. Xóa phiếu yêu cầu ở bảng cha
                    string sqlTicket = "DELETE FROM YeuCauHoTro WHERE MaTicket = @MaTicket";
                    SqlCommand cmd2 = new SqlCommand(sqlTicket, conn, tran);
                    cmd2.Parameters.AddWithValue("@MaTicket", maTicket);
                    int rows = cmd2.ExecuteNonQuery();

                    tran.Commit();
                    return rows > 0;
                }
                catch
                {
                    tran.Rollback();
                    throw;
                }
            }
        }
        // TAB 1: Gửi sự cố mới dùng SqlTransaction (Lưu đồng thời 2 bảng)
        public bool ThemSuCo(YeuCauHoTroDTO tc)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlTransaction trans = conn.BeginTransaction();
                try
                {
                    // Bước 1: Thêm vào bảng YeuCauHoTro và lấy MaTicket vừa tạo
                    string sql1 = @"INSERT INTO YeuCauHoTro (TieuDe, MoTa, MaLoai, NguoiGuiID, MucDoUuTien, TrangThai)
                                    VALUES (@TieuDe, @MoTa, @MaLoai, @NguoiGuiID, @MucDoUuTien, N'Mới tiếp nhận');
                                    SELECT SCOPE_IDENTITY();";
                    SqlCommand cmd1 = new SqlCommand(sql1, conn, trans);
                    cmd1.Parameters.AddWithValue("@TieuDe", tc.TieuDe);
                    cmd1.Parameters.AddWithValue("@MoTa", tc.MoTa);
                    cmd1.Parameters.AddWithValue("@MaLoai", tc.MaLoai);
                    cmd1.Parameters.AddWithValue("@NguoiGuiID", tc.NguoiGuiID);
                    cmd1.Parameters.AddWithValue("@MucDoUuTien", tc.MucDoUuTien);
                    int maTicketMoi = Convert.ToInt32(cmd1.ExecuteScalar());

                    // Bước 2: Ghi 1 dòng vào bảng LichSuXuLy
                    string sql2 = "INSERT INTO LichSuXuLy (MaTicket, NoiDung) VALUES (@MaTicket, N'Tạo yêu cầu hỗ trợ mới')";
                    SqlCommand cmd2 = new SqlCommand(sql2, conn, trans);
                    cmd2.Parameters.AddWithValue("@MaTicket", maTicketMoi);
                    cmd2.ExecuteNonQuery();

                    trans.Commit();
                    return true;
                }
                catch
                {
                    trans.Rollback();
                    return false;
                }
            }
        }

        // TAB 2 & TAB 3: Tìm kiếm và lọc bằng SqlParameter
        public DataTable TimKiemSuCo(string tuKhoa, string trangThai)
        {
            string sql = @"SELECT yc.MaTicket AS [Mã Phiếu], yc.TieuDe AS [Tiêu đề], l.TenLoai AS [Loại sự cố],
                                  nd.HoTen AS [Người gửi], yc.MucDoUuTien AS [Ưu tiên], 
                                  yc.TrangThai AS [Trạng thái], yc.NgayTao AS [Ngày tạo], yc.MoTa AS [Mô tả]
                           FROM YeuCauHoTro yc
                           JOIN LoaiSuCo l ON yc.MaLoai = l.MaLoai
                           JOIN NguoiDung nd ON yc.NguoiGuiID = nd.MaND
                           WHERE yc.TieuDe LIKE @TuKhoa";

            if (trangThai != "Tất cả")
            {
                sql += " AND yc.TrangThai = @TrangThai";
            }

            sql += " ORDER BY yc.MaTicket DESC";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@TuKhoa", "%" + tuKhoa + "%");
                if (trangThai != "Tất cả")
                {
                    cmd.Parameters.AddWithValue("@TrangThai", trangThai);
                }

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // TAB 3: Cập nhật trạng thái xử lý dùng SqlTransaction
        public bool CapNhatTrangThai(int maTicket, string trangThaiMoi)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlTransaction trans = conn.BeginTransaction();
                try
                {
                    // Bước 1: Cập nhật trạng thái phiếu
                    string sql1 = "UPDATE YeuCauHoTro SET TrangThai = @TrangThai WHERE MaTicket = @MaTicket";
                    SqlCommand cmd1 = new SqlCommand(sql1, conn, trans);
                    cmd1.Parameters.AddWithValue("@TrangThai", trangThaiMoi);
                    cmd1.Parameters.AddWithValue("@MaTicket", maTicket);
                    cmd1.ExecuteNonQuery();

                    // Bước 2: Lưu lịch sử xử lý
                    string sql2 = "INSERT INTO LichSuXuLy (MaTicket, NoiDung) VALUES (@MaTicket, @NoiDung)";
                    SqlCommand cmd2 = new SqlCommand(sql2, conn, trans);
                    cmd2.Parameters.AddWithValue("@MaTicket", maTicket);
                    cmd2.Parameters.AddWithValue("@NoiDung", "Đổi trạng thái thành: " + trangThaiMoi);
                    cmd2.ExecuteNonQuery();

                    trans.Commit();
                    return true;
                }
                catch
                {
                    trans.Rollback();
                    return false;
                }
            }
        }
    }
}