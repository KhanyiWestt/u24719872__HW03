using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Threading.Tasks;
using System.Web.Mvc;
using u24719872__HW03.Models;
using System.Data.Entity;
using System.Net;

namespace u24719872__HW03.Controllers
{
    public class MaintainController : Controller
    {
        private BikeStoresDBContext _dbContext = new BikeStoresDBContext();

        public async Task<ActionResult> Index(int? staffId, int? customerId, int? productId, int? brandId, int? categoryId)
        {
            // Start with base product query
            var productsQuery = _dbContext.products
                .Include(p => p.brands)
                .Include(p => p.categories);

            // Apply brand filter if provided
            if (brandId.HasValue && brandId > 0)
            {
                productsQuery = productsQuery.Where(p => p.brand_id == brandId.Value);
            }

            // Apply category filter if provided
            if (categoryId.HasValue && categoryId > 0)
            {
                productsQuery = productsQuery.Where(p => p.category_id == categoryId.Value);
            }

            var vm = new CombinedViewModel
            {
                StaffList = await _dbContext.staffs.Include(s => s.stores).Include(s => s.staffs2).ToListAsync(),
                CustomerList = await _dbContext.customers.ToListAsync(),
                ProductList = await productsQuery.ToListAsync(), // Use filtered products
                store = await _dbContext.stores.ToListAsync(),
                brand = await _dbContext.brands.ToListAsync(),
                category = await _dbContext.categories.ToListAsync(),
                SelectedStaffId = staffId,
                SelectedCustomerId = customerId,
                SelectedProductId = productId,
                BrandFilter = brandId,
                CategoryFilter = categoryId
            };

            if (customerId.HasValue)
            {
                vm.PurchasedProducts = await _dbContext.orders
                    .Where(o => o.customer_id == customerId.Value)
                    .SelectMany(o => o.order_items)
                    .Select(oi => oi.products)
                    .Include(p => p.brands)
                    .Include(p => p.categories)
                    .Distinct()
                    .ToListAsync();
            }

            if (staffId.HasValue)
            {
                vm.SoldProducts = await _dbContext.orders
                    .Where(o => o.staff_id == staffId.Value)
                    .SelectMany(o => o.order_items)
                    .Select(oi => oi.products)
                    .Include(p => p.brands)
                    .Include(p => p.categories)
                    .Distinct()
                    .ToListAsync();
            }

            return View(vm);
        }

        public async Task<ActionResult> EditStaff(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            staffs staff = await _dbContext.staffs.FindAsync(id);
            if (staff == null)
            {
                return HttpNotFound();
            }
            return View(staff);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> EditStaff([Bind(Include = "staff_id,first_name,last_name,email,phone,active,store_id,manager_id")] staffs staff)
        {
            if (ModelState.IsValid)
            {
                _dbContext.Entry(staff).State = EntityState.Modified;
                await _dbContext.SaveChangesAsync();
            }
            return RedirectToAction("Index");
        }

        public async Task<ActionResult> DeleteStaff(int? staff_id)
        {
            if (staff_id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            var staff = await _dbContext.staffs.FindAsync(staff_id);
            if (staff == null)
            {
                return HttpNotFound();
            }
            return View(staff);
        }

        [HttpPost, ActionName("DeleteStaff")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteStaffConfirmed(int staff_id)
        {
            staffs staff = await _dbContext.staffs.FindAsync(staff_id);

            _dbContext.staffs.Remove(staff);
            await _dbContext.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        // CUSTOMER
        public async Task<ActionResult> EditCustomer(int? customer_id)
        {
            if (customer_id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            customers customer = await _dbContext.customers.FindAsync(customer_id);
            if (customer == null)
            {
                return HttpNotFound();
            }
            return View(customer);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> EditCustomer([Bind(Include = "customer_id,first_name,last_name,phone,email,street,city,state,zip_code")] customers customer)
        {
            if (ModelState.IsValid)
            {
                _dbContext.Entry(customer).State = EntityState.Modified;
                await _dbContext.SaveChangesAsync();
            }
            return RedirectToAction("Index");
        }

        public async Task<ActionResult> DeleteCustomer(int? customer_id)
        {
            if (customer_id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            customers customer = await _dbContext.customers.FindAsync(customer_id);
            if (customer == null)
            {
                return HttpNotFound();
            }
            return View(customer);
        }

        [HttpPost, ActionName("DeleteCustomer")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteCustomerConfirmed(int customer_id)
        {
            customers customer = await _dbContext.customers.FindAsync(customer_id);
            _dbContext.customers.Remove(customer);
            await _dbContext.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        // PRODUCTS
        public async Task<ActionResult> EditProduct(int? product_id)
        {
            if (product_id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            products product = await _dbContext.products.FindAsync(product_id);
            if (product == null)
            {
                return HttpNotFound();
            }

            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> EditProduct([Bind(Include = "product_id,product_name,brand_id,category_id,model_year,list_price")] products product)
        {
            if (ModelState.IsValid)
            {
                _dbContext.Entry(product).State = EntityState.Modified;
                await _dbContext.SaveChangesAsync();
            }
            return RedirectToAction("Index");
        }

        public async Task<ActionResult> DeleteProduct(int? product_id)
        {
            if (product_id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            products product = await _dbContext.products.FindAsync(product_id);
            if (product == null)
            {
                return HttpNotFound();
            }
            return View(product);
        }

        [HttpPost, ActionName("DeleteProduct")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteProductConfirmed(int product_id)
        {
            products product = await _dbContext.products.FindAsync(product_id);
            _dbContext.products.Remove(product);
            await _dbContext.SaveChangesAsync();
            return RedirectToAction("Index");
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