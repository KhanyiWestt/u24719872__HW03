using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using u24719872__HW03.Models;
using System.Threading.Tasks;

namespace u24719872__HW03.Controllers
{
    public class StaffListController : Controller
    {
        private BikeStoresDBContext _dbContext = new BikeStoresDBContext();
        // GET: StaffList
        public async Task<ActionResult> Index()
        {
            var staffList = await _dbContext.staffs.Include(s => s.stores)
                .Include(s => s.staffs2) // manager
                .OrderBy(s => s.staff_id)
                .ThenBy(s => s.first_name)
                .ToListAsync();

            var vm = new CombinedViewModel
            {
                StaffList = staffList,
                staff = staffList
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