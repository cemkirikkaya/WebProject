using Microsoft.AspNetCore.Mvc;
using System.Data.Entity;
using WebProject.Models.classes;
namespace WebProject.Controllers
{
    public class AdminController : Controller
    {
        Context context = new Context();
        public IActionResult Index()
        {
            var degerler = context.Yeteneklers.ToList();
            return View(degerler);
        }

        [HttpGet]
        public ActionResult YeniYetenek()
        {
            return View();
        }

        [HttpPost]
        public ActionResult YeniYetenek(Yetenekler y)
        {
            context.Yeteneklers.Add(y);
            context.SaveChanges();
            return View();
        }

        public ActionResult YetenekSil(int id)
        {
            var deger = context.Yeteneklers.Find(id);
            context.Yeteneklers.Remove(deger);
            context.SaveChanges();
            return RedirectToAction("Index");
        }

        [HttpGet]
        public ActionResult YetenekGüncelle(int id)
        {
            var deger = context.Yeteneklers.Find(id);
            return View(deger);
        }

        [HttpPost]
        public ActionResult YetenekGüncelle(Yetenekler y)
        {
            var deger = context.Yeteneklers.Find(y.ID);
            if (deger == null)
                return NotFound();

            deger.Aciklama = y.Aciklama;
            deger.Deger = y.Deger;

            context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
