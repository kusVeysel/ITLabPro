using System.Web.Mvc;

namespace ITLab.UIAdmin.Controllers
{
    public class HomeController : BaseController
    {
        // GET: Home
        public ActionResult Index()
        {
            return View(service.ProductService.GetAll());
        }

    }
}