using NguyenThiYenNhu.SachOnline.Models;
using System.Linq;
using System.Web.Mvc;

namespace NguyenThiYenNhu.SachOnline.Areas.Admin.Controllers
{
    public class DONHANGController : Controller
    {
        SachOnlineEntities2 db = new SachOnlineEntities2();

        public ActionResult Index()
        {
            var lstDH = db.DONDATHANGs.ToList();
            return View(lstDH);
        }

        public ActionResult ChiTiet(int id)
        {
            var lstCTDH = db.CHITIETDATHANGs.Where(n => n.MaDonHang == id).ToList();
            ViewBag.MaDonHang = id;
            return View(lstCTDH);
        }

        public ActionResult DuyetDon(int id)
        {
            var dh = db.DONDATHANGs.SingleOrDefault(n => n.MaDonHang == id);
            if (dh != null)
            {
                dh.TinhTrangGiaoHang = 2;
                dh.DaThanhToan = true;
                db.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        public ActionResult Delete(int id)
        {
            var ctdh = db.CHITIETDATHANGs.Where(n => n.MaDonHang == id).ToList();
            db.CHITIETDATHANGs.RemoveRange(ctdh);
            var dh = db.DONDATHANGs.SingleOrDefault(n => n.MaDonHang == id);
            if (dh != null) db.DONDATHANGs.Remove(dh);
            db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}