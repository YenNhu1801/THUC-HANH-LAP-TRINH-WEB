using NguyenThiYenNhu.SachOnline.Models;
using System.Linq;
using System.Web.Mvc;
using System.IO;
using System.Web;

namespace NguyenThiYenNhu.SachOnline.Areas.Admin.Controllers
{
    public class SACHController : Controller
    {
        SachOnlineEntities2 db = new SachOnlineEntities2();

        public ActionResult Index()
        {
            return View(db.SACHes.ToList());
        }

        [HttpGet]
        public ActionResult Create()
        {
            ViewBag.MaCD = new SelectList(db.CHUDEs.ToList(), "MaCD", "TenChuDe");
            ViewBag.MaNXB = new SelectList(db.NHAXUATBANs.ToList(), "MaNXB", "TenNXB");
            return View();
        }

        [HttpPost]
        [ValidateInput(false)] // ← THÊM DÒNG NÀY
        public ActionResult Create(SACH s, HttpPostedFileBase fileAnhBia)
        {
            if (fileAnhBia != null && fileAnhBia.ContentLength > 0)
            {
                string fileName = Path.GetFileName(fileAnhBia.FileName);
                string path = Path.Combine(Server.MapPath("~/Images"), fileName);
                fileAnhBia.SaveAs(path);
                s.AnhBia = fileName;
            }
            db.SACHes.Add(s);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        [HttpGet]
        public ActionResult Edit(int id)
        {
            var s = db.SACHes.SingleOrDefault(n => n.MaSach == id);
            ViewBag.MaCD = new SelectList(db.CHUDEs.ToList(), "MaCD", "TenChuDe", s.MaCD);
            ViewBag.MaNXB = new SelectList(db.NHAXUATBANs.ToList(), "MaNXB", "TenNXB", s.MaNXB);
            return View(s);
        }

        [HttpPost]
        [ValidateInput(false)] // ← THÊM DÒNG NÀY
        public ActionResult Edit(SACH s, HttpPostedFileBase fileAnhBia)
        {
            var sach = db.SACHes.SingleOrDefault(n => n.MaSach == s.MaSach);
            sach.TenSach = s.TenSach;
            sach.MoTa = s.MoTa;
            sach.GiaBan = s.GiaBan;
            sach.SoLuongBan = s.SoLuongBan;
            sach.MaCD = s.MaCD;
            sach.MaNXB = s.MaNXB;
            if (fileAnhBia != null && fileAnhBia.ContentLength > 0)
            {
                string fileName = Path.GetFileName(fileAnhBia.FileName);
                string path = Path.Combine(Server.MapPath("~/Images"), fileName);
                fileAnhBia.SaveAs(path);
                sach.AnhBia = fileName;
            }
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        public ActionResult Delete(int id)
        {
            var sach = db.SACHes.SingleOrDefault(n => n.MaSach == id);
            if (sach != null)
            {
                db.SACHes.Remove(sach);
                db.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}