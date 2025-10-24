
using LTW08_01.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;


namespace LTW08_01.Controllers
{
    public class HomeController : Controller
    {
        qlTinEntities data = new qlTinEntities();
        public ActionResult Index()
        {
            List<Theloaitin> ds = data.Theloaitins.ToList();
            return View(ds);
        }

        public ActionResult ThemMoi()
        {
            return View();
        }

        [HttpPost]
        public ActionResult ThemMoi(Theloaitin ltin)
        {
            data.Theloaitins.Add(ltin);
            data.SaveChanges();
            return RedirectToAction("Index");
        }

        public ActionResult Edit(int id)
        {
            Theloaitin tl = data.Theloaitins.SingleOrDefault(item => item.IDLoai == id);

            return View(tl);
        }
        [HttpPost]
        public ActionResult Edit(Theloaitin tlform)
        {
            Theloaitin tl = data.Theloaitins.SingleOrDefault(item => item.IDLoai == tlform.IDLoai);

            tl.Tentheloai = tlform.Tentheloai;

            UpdateModel(tl);
            data.SaveChanges();
            return RedirectToAction("Index");
        }
        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
        public ActionResult Details(int id)
        {
            var Details_tin = data.Theloaitins.Where(m => m.IDLoai == id).First();

            return View(Details_tin);
        }

        public ActionResult Delete(int id)
        {
            var D_tin = data.Theloaitins.Where(m => m.IDLoai == id).First();

            return View(D_tin);
        }
        [HttpPost]
        public ActionResult Delete(int id, FormCollection collection)
        {
            var D_tin = data.Theloaitins.Where(m => m.IDLoai == id).First();

            data.Theloaitins.Remove(D_tin);
            data.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
