using NguyenThiYenNhu.SachOnline.Models;
using System.Linq;
using System.Web.Mvc;

namespace NguyenThiYenNhu.SachOnline.Areas.Admin.Controllers
{
    public class NHAXUATBANController : Controller
    {
        SachOnlineEntities2 db = new SachOnlineEntities2();

        public ActionResult Index()
        {
            return View(db.NHAXUATBANs.ToList());
        }

        [HttpGet]
        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Create(NHAXUATBAN nxb)
        {
            db.NHAXUATBANs.Add(nxb);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        [HttpGet]
        public ActionResult Edit(int id)
        {
            var nxb = db.NHAXUATBANs.SingleOrDefault(n => n.MaNXB == id);
            return View(nxb);
        }

        [HttpPost]
        public ActionResult Edit(NHAXUATBAN nxb)
        {
            var n = db.NHAXUATBANs.SingleOrDefault(x => x.MaNXB == nxb.MaNXB);
            n.TenNXB = nxb.TenNXB;
            n.DiaChi = nxb.DiaChi;
            n.DienThoai = nxb.DienThoai;
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        public ActionResult Delete(int id)
        {
            var nxb = db.NHAXUATBANs.SingleOrDefault(n => n.MaNXB == id);
            if (nxb != null)
            {
                db.NHAXUATBANs.Remove(nxb);
                db.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}