using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Threading.Tasks;
using System.Web.Mvc;
using u24719872__HW03.Models;
using System.Data.Entity;

namespace u24719872__HW03.Controllers
{
    public class ProductListController : Controller
    {
        private BikeStoresDBContext _dbContext = new BikeStoresDBContext();

        // GET: ProductList
        public async Task<ActionResult> Index()
        {
            var productList = await _dbContext.products
                .Include(p => p.brands)
                .Include(p => p.categories)
                .OrderBy(p => p.product_id)
                .ToListAsync();

            var vm = new CombinedViewModel
            {
                ProductList = productList,
                product = productList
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