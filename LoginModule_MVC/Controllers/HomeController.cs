using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data;
using System.Data.Entity;
using LoginModule_MVC.Models;

namespace LoginModule_MVC.Controllers
{
    public class HomeController : Controller
    {
        // GET: Home
        public ActionResult Login()
        {
            return View();
        }

        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Login(TblLogin r1)
        {
            using(DataLoginEntities db=new DataLoginEntities())
            {
                if(ModelState.IsValid)
                {
                    var log = db.TblLogins.Where(a => a.userName.Equals(r1.userName) && a.pass.Equals(r1.pass)).FirstOrDefault();
                    if(log!=null)
                    {
                        return RedirectToAction("Index");
                    }

                    ModelState.Clear();
                }
            }
            return View();
        }
    }
}