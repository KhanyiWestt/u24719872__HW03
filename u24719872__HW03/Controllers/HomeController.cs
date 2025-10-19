using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using u24719872__HW03.Models;

namespace u24719872__HW03.Controllers
{
    public class HomeController : Controller
    {
        private BikeStoresDBContext _dbContext = new BikeStoresDBContext(); //Object that will create an instance and will allows us to get the database information
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }

        public ActionResult CombinedDetails()
        {
            return View();
        }
    }
}