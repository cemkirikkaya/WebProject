using Microsoft.AspNetCore.Mvc;
using System.Data.Entity;
using WebProject.Models.classes;
using System.Linq;
using System.Data.Entity;

namespace WebProject.Controllers
{
    public class DefaultController : Controller
    {
        Context context = new Context();

        public IActionResult Index()
        {
            var degerler = context.Yeteneklers.ToList();
            if (degerler == null)
            {
                return View(new List<Yetenekler>());
            }
            return View(degerler);
        }
    }
}
