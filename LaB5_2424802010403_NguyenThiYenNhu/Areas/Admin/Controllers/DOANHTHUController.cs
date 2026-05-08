using NguyenThiYenNhu.SachOnline.Models;
using System.Linq;
using System.Web.Mvc;
using System.Collections.Generic;

namespace NguyenThiYenNhu.SachOnline.Areas.Admin.Controllers
{
    public class DOANHTHUController : Controller
    {
        SachOnlineEntities2 db = new SachOnlineEntities2();

        public ActionResult Index()
        {
            // Tổng doanh thu
            ViewBag.TongDoanhThu = db.CHITIETDATHANGs
                .Sum(n => n.SoLuong * n.DonGia) ?? 0;

            // Tổng số đơn hàng
            ViewBag.TongDonHang = db.DONDATHANGs.Count();

            // Tổng số khách hàng
            ViewBag.TongKhachHang = db.KHACHHANGs.Count();

            // Tổng số sách
            ViewBag.TongSach = db.SACHes.Count();

            // Thay đoạn doanhThuThang bằng này:
            var doanhThuThang = db.DONDATHANGs
                .Where(n => n.NgayDat.HasValue && n.NgayDat.Value.Year == System.DateTime.Now.Year)
                .GroupBy(n => n.NgayDat.Value.Month)
                .OrderBy(g => g.Key)
                .ToList()
                .Select(g => new System.Collections.Generic.KeyValuePair<int, double>(
                    g.Key,
                    (double)(g.SelectMany(d => d.CHITIETDATHANGs).Sum(ct => ct.SoLuong * ct.DonGia) ?? 0)
                )).ToList();

            ViewBag.DoanhThuThang = doanhThuThang;
            // Top 5 sách bán chạy
            var topSach = db.CHITIETDATHANGs
                .GroupBy(n => n.MaSach)
                .Select(g => new
                {
                    TenSach = g.FirstOrDefault().SACH.TenSach,
                    SoLuong = g.Sum(n => n.SoLuong) ?? 0,
                    DoanhThu = g.Sum(n => n.SoLuong * n.DonGia) ?? 0
                })
                .OrderByDescending(n => n.SoLuong)
                .Take(5)
                .ToList();

            ViewBag.TopSach = topSach;

            return View();
        }
    }
}