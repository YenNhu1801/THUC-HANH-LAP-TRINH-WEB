using NguyenThiYenNhu.SachOnline.Models;
using System.Linq;
using System.Web.Mvc;

namespace NguyenThiYenNhu.SachOnline.Areas.Admin.Controllers
{
    public class CHUDEController : Controller
    {
        SachOnlineEntities2 db = new SachOnlineEntities2();

        public ActionResult Index()
        {
            return View(db.CHUDEs.ToList());
        }

        [HttpGet]
        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Create(CHUDE cd)
        {
            db.CHUDEs.Add(cd);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        [HttpGet]
        public ActionResult Edit(int id)
        {
            var cd = db.CHUDEs.SingleOrDefault(n => n.MaCD == id);
            return View(cd);
        }

        [HttpPost]
        public ActionResult Edit(CHUDE cd)
        {
            var c = db.CHUDEs.SingleOrDefault(n => n.MaCD == cd.MaCD);
            c.TenChuDe = cd.TenChuDe;
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        public ActionResult Delete(int id)
        {
            var cd = db.CHUDEs.SingleOrDefault(n => n.MaCD == id);
            if (cd != null)
            {
                db.CHUDEs.Remove(cd);
                db.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}