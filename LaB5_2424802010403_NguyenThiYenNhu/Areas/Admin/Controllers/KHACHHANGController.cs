using NguyenThiYenNhu.SachOnline.Models;
using System.Linq;
using System.Web.Mvc;

namespace NguyenThiYenNhu.SachOnline.Areas.Admin.Controllers
{
    public class KHACHHANGController : Controller
    {
        SachOnlineEntities2 db = new SachOnlineEntities2();

        public ActionResult Index()
        {
            var lstKH = db.KHACHHANGs.ToList();
            return View(lstKH);
        }

        public ActionResult Delete(int id)
        {
            var kh = db.KHACHHANGs.SingleOrDefault(n => n.MaKH == id);
            if (kh != null)
            {
                db.KHACHHANGs.Remove(kh);
                db.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}