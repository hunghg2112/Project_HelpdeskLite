using System.Data.SqlClient;
using HelpdeskLite.DTO;

namespace HelpdeskLite.DAL
{
    public class DatabaseAccess
    {
        protected static string connectionString = @"Server=(localdb)\MSSQLLocalDB;Database=HelpdeskDB;Integrated Security=True;TrustServerCertificate=True;";
    }

    public class AuthDAL : DatabaseAccess
    {
        public NguoiDungDTO DangNhap(string user, string pass)
        {
            string sql = "SELECT MaND, HoTen, TenDangNhap, VaiTro FROM NguoiDung WHERE TenDangNhap = @User AND MatKhau = @Pass";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@User", user);
                cmd.Parameters.AddWithValue("@Pass", pass);
                conn.Open();

                SqlDataReader r = cmd.ExecuteReader();
                if (r.Read())
                {
                    return new NguoiDungDTO
                    {
                        MaND = (int)r["MaND"],
                        HoTen = r["HoTen"].ToString(),
                        TenDangNhap = r["TenDangNhap"].ToString(),
                        VaiTro = r["VaiTro"].ToString()
                    };
                }
            }
            return null;
        }
    }
}