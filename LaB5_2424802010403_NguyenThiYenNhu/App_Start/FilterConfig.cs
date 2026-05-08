using System.Web;
using System.Web;
using System.Web.Mvc;

namespace NguyenThiYenNhu.SachOnline
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());
        }
    }
}
