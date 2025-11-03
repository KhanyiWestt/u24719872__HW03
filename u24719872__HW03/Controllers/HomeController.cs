using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using u24719872__HW03.Models;

namespace u24719872__HW03.Controllers
{
    public class HomeController : Controller
    {
        private const int PageSize = 1; // Show only one item per page
        private BikeStoresDBContext _dbContext = new BikeStoresDBContext();

        public async Task<ActionResult> Index(int? brandId, int? categoryId, int staffPage = 1, int customerPage = 1, int productPage = 1)
        {
            // Ensure page numbers are at least 1
            staffPage = Math.Max(1, staffPage);
            customerPage = Math.Max(1, customerPage);
            productPage = Math.Max(1, productPage);

            // Staff with their orders and sold products - only one per page
            var staffQuery = _dbContext.staffs
                .Include(s => s.stores)
                .Include(s => s.orders.Select(o => o.order_items.Select(oi => oi.products)))
                .AsQueryable();

            var countingStaff = await staffQuery.CountAsync();
            var listOfStaff = await staffQuery
                .OrderBy(s => s.staff_id)
                .Skip((staffPage - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();

            // Customers with their orders and purchased products - only one per page
            var customerQuery = _dbContext.customers
                .Include(c => c.orders.Select(o => o.order_items.Select(oi => oi.products)))
                .AsQueryable();

            var countingCustomer = await customerQuery.CountAsync();
            var ListOfCustomers = await customerQuery
                .OrderBy(c => c.customer_id)
                .Skip((customerPage - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();

            // Products with filtering - only one per page
            var productsQuery = _dbContext.products
                .Include(p => p.brands)
                .Include(p => p.categories)
                .AsQueryable();

            if (brandId.HasValue && brandId.Value > 0)
                productsQuery = productsQuery.Where(p => p.brand_id == brandId.Value);
            if (categoryId.HasValue && categoryId.Value > 0)
                productsQuery = productsQuery.Where(p => p.category_id == categoryId.Value);

            var countingProducts = await productsQuery.CountAsync();
            var ListOfProducts = await productsQuery
                .OrderBy(p => p.product_id)
                .Skip((productPage - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();

            var ListOfBrands = await _dbContext.brands.ToListAsync();
            var ListOfCategory = await _dbContext.categories.ToListAsync();
            var stores = await _dbContext.stores.ToListAsync();
            var managers = await _dbContext.staffs.ToListAsync();

            var viewModel = new CombinedViewModel
            {
                staff = listOfStaff,
                customer = ListOfCustomers,
                brand = ListOfBrands,
                category = ListOfCategory,
                product = ListOfProducts,
                store = stores,
                manager = managers
            };

            ViewBag.StaffPage = staffPage;
            ViewBag.StaffTotalPages = (int)Math.Ceiling((double)countingStaff / PageSize);
            ViewBag.CustomerPage = customerPage;
            ViewBag.CustomerTotalPages = (int)Math.Ceiling((double)countingCustomer / PageSize);
            ViewBag.ProductPage = productPage;
            ViewBag.ProductTotalPages = (int)Math.Ceiling((double)countingProducts / PageSize);
            ViewBag.SelectedBrandId = brandId;
            ViewBag.SelectedCategoryId = categoryId;

            return View(viewModel);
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

        // GET: Creating Staff
        public async Task<ActionResult> CreateStaff()
        {
            ViewBag.store_id = new SelectList(await _dbContext.stores.ToListAsync(), "store_id", "store_name");
            ViewBag.manager_id = new SelectList(await _dbContext.staffs.ToListAsync(), "staff_id", "FullName");
            return View();
        }

        // POST: Creating Staff
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> CreateStaff([Bind(Include = "staff_id,first_name,last_name,email,phone,active,store_id,manager_id")] staffs staffs)
        {
            if (ModelState.IsValid)
            {
                _dbContext.staffs.Add(staffs);
                await _dbContext.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            ViewBag.store_id = new SelectList(await _dbContext.stores.ToListAsync(), "store_id", "store_name", staffs.store_id);
            ViewBag.manager_id = new SelectList(await _dbContext.staffs.ToListAsync(), "staff_id", "FullName", staffs.manager_id);
            return View(staffs);
        }

        // CREATING CUSTOMERS
        public ActionResult CreateCustomer()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> CreateCustomer([Bind(Include = "first_name,last_name,phone,email,street,city,state,zip_code")] customers Customers)
        {
            if (ModelState.IsValid)
            {
                _dbContext.customers.Add(Customers);
                await _dbContext.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            return View(Customers);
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