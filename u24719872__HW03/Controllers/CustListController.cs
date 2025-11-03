using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using u24719872__HW03.Models;
using System.Threading.Tasks;
using System.Data.Entity; // Add this missing using directive

namespace u24719872__HW03.Controllers
{
    public class CustListController : Controller
    {
        private BikeStoresDBContext _dbContext = new BikeStoresDBContext();

        // GET: CustList
        public async Task<ActionResult> Index()
        {
            var customerList = await _dbContext.customers
                .OrderBy(c => c.customer_id)
                .ThenBy(c => c.first_name)
                .ToListAsync();

            var vm = new CombinedViewModel
            {
                CustomerList = customerList,
                customer = customerList
            };

            return View(vm);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _dbContext.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}