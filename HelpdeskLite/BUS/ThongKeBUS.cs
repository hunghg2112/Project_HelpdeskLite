using System.Data;
using HelpdeskLite.DAL;

namespace HelpdeskLite.BUS
{
    public class ThongKeBUS
    {
        private ThongKeDAL dal = new ThongKeDAL();

        public int DemTongPhieu() => dal.DemSoPhieu();
        public int DemMoiTiepNhan() => dal.DemSoPhieu("Mới tiếp nhận");
        public int DemDangXuLy() => dal.DemSoPhieu("Đang xử lý");
        public int DemHoanThanh() => dal.DemSoPhieu("Hoàn thành");
        public DataTable ThongKeTheoLoai() => dal.ThongKeTheoLoai();
        public DataTable ThongKeTheoUuTien() => dal.ThongKeTheoUuTien();
    }
}