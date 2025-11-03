using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Threading.Tasks;
using Newtonsoft.Json;
using u24719872__HW03.Models;
using System.Data.Entity;
using System.Web.Helpers;
using System.IO;


namespace u24719872__HW03.Controllers
{
    public class ReportController : Controller
    {
        private BikeStoresDBContext _dbContext = new BikeStoresDBContext();
        // GET: Report
        private readonly string reportDir;
        public ReportController()
        {
            reportDir = System.Web.HttpContext.Current.Server.MapPath("~/App_Data/Reports");
            if (!Directory.Exists(reportDir))
                Directory.CreateDirectory(reportDir);
        }
        public ActionResult Index()
        {
            var files = Directory.GetFiles(reportDir)
                                 .Select(f => new FileInfo(f))
                                 .OrderByDescending(f => f.CreationTime)
                                 .ToList();
            ViewBag.Files = files;


            return View();
        }

        public async Task<JsonResult> GetPopularProductReport()
        {
            var popularProducts = await _dbContext.order_items
                .GroupBy(oi => oi.products.product_name)
                .Select(g => new { Label = g.Key, Y = g.Sum(x => x.quantity) })
                .OrderByDescending(x => x.Y)
                .ToListAsync();

            return Json(popularProducts, JsonRequestBehavior.AllowGet);
        }

        public async Task<JsonResult> CurrentSalesReport()
        {
            var currentSales = await (from o in _dbContext.orders
                                      join oi in _dbContext.order_items on o.order_id equals oi.order_id
                                      join c in _dbContext.customers on o.customer_id equals c.customer_id
                                      join p in _dbContext.products on oi.product_id equals p.product_id
                                      join s in _dbContext.staffs on o.staff_id equals s.staff_id
                                      select new
                                      {
                                          Customer = c.first_name + " " + c.last_name,
                                          Product = p.product_name,
                                          Staff = s.first_name + " " + s.last_name,
                                          Quantity = oi.quantity,
                                          Date = o.order_date
                                      }).ToListAsync();
            return Json(currentSales, JsonRequestBehavior.AllowGet);
        }
        public async Task<JsonResult> StockItemsReport()
        {
            var soldProductIds = await _dbContext.order_items.Select(o => o.product_id).Distinct().ToListAsync();
            var stockItems = await _dbContext.stocks
                .Where(st => !soldProductIds.Contains(st.product_id))
                .Select(st => new
                {
                    Product = st.products.product_name,
                    Brand = st.products.brands.brand_name,
                    Category = st.products.categories.category_name,
                    Quantity = st.quantity
                }).ToListAsync();
            return Json(stockItems, JsonRequestBehavior.AllowGet);
        }
        public async Task<JsonResult> OrderHistoryReport(int? customerId)
        {
            var orderHistory = _dbContext.orders.Include(o => o.order_items)
                                 .Include(o => o.customers)
                                 .Include(o => o.staffs);
            if (customerId.HasValue)
                orderHistory = orderHistory.Where(o => o.customer_id == customerId);

            var history = await orderHistory.Select(o => new
            {
                Customer = o.customers.first_name + " " + o.customers.last_name,
                Staff = o.staffs.first_name + " " + o.staffs.last_name,
                OrderDate = o.order_date,
                Products = o.order_items.Select(i => i.products.product_name).ToList()
            }).ToListAsync();

            return Json(history, JsonRequestBehavior.AllowGet);
        }
        public async Task<JsonResult> SalesFrequencyReport()
        {
            var frequency = await _dbContext.orders
                .GroupBy(o => new { Month = o.order_date.Month, Year = o.order_date.Year })
                .Select(g => new
                {
                    Label = g.Key.Month + "/" + g.Key.Year,
                    Y = g.Count()
                })
                .OrderBy(g => g.Label)
                .ToListAsync();

            return Json(frequency, JsonRequestBehavior.AllowGet);
        }
        public async Task<JsonResult> DurationAnalysisReport()
        {
            var durations = await _dbContext.orders
                .Where(o => o.shipped_date != null)
                .Select(o => DbFunctions.DiffDays(o.order_date, o.shipped_date))
                .ToListAsync();

            var avgDays = durations.Average(d => d.Value);

            return Json(new { AverageDeliveryDays = avgDays }, JsonRequestBehavior.AllowGet);
        }

        public async Task<JsonResult> CustomerPerformanceReport()
        {
            var ranking = await _dbContext.orders
                .GroupBy(o => o.customers)
                .Select(g => new
                {
                    Label = g.Key.first_name + " " + g.Key.last_name,
                    Y = g.SelectMany(x => x.order_items).Sum(i => i.quantity)
                })
                .OrderByDescending(x => x.Y)
                .ToListAsync();

            return Json(ranking, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult SaveReport(string fileName, string fileType, string jsonData)
        {
            string path = Path.Combine(reportDir, $"{fileName}.{fileType}");

            if (System.IO.File.Exists(path))
                System.IO.File.Delete(path);

            if (fileType.Equals("json", StringComparison.OrdinalIgnoreCase))
            {
                System.IO.File.WriteAllText(path, jsonData);
            }
            else if (fileType.Equals("csv", StringComparison.OrdinalIgnoreCase))
            {
                var items = JsonConvert.DeserializeObject<List<dynamic>>(jsonData);
                string csv = string.Join("\n", items.Select(i => $"{i.Label},{i.Y}"));
                System.IO.File.WriteAllText(path, csv);
            }

            return RedirectToAction("Index");
        }

        public FileResult Download(string name)
        {
            string filePath = Path.Combine(reportDir, name);
            return File(filePath, MimeMapping.GetMimeMapping(filePath), name);
        }

        public ActionResult Delete(string name)
        {
            string filePath = Path.Combine(reportDir, name);
            if (System.IO.File.Exists(filePath))
                System.IO.File.Delete(filePath);
            return RedirectToAction("Index");
        }
    }
}