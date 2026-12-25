using ITLab.BLL.Repository.Service;
using System.Web.Mvc;

namespace ITLab.UIAdmin.Controllers
{
    public class BaseController : Controller
    {
        protected EntityService service = new EntityService();
    }
}