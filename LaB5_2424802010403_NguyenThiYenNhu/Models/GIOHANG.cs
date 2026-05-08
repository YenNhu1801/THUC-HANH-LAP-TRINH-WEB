using System.Linq;

namespace NguyenThiYenNhu.SachOnline.Models
{
    public class GioHang
    {
        public int iMaSach { get; set; }
        public string sTenSach { get; set; }
        public string sAnhBia { get; set; }
        public double dDonGia { get; set; }
        public int iSoLuong { get; set; }
        public double dThanhTien
        {
            get { return iSoLuong * dDonGia; }
        }

        public GioHang(int maSach)
        {
            iMaSach = maSach;
            SachOnlineEntities2 db = new SachOnlineEntities2();
            var sach = db.SACHes.SingleOrDefault(s => s.MaSach == maSach);
            if (sach != null)
            {
                sTenSach = sach.TenSach;
                sAnhBia = sach.AnhBia;
                dDonGia = (double)sach.GiaBan;
                iSoLuong = 1;
            }
        }
    }
}