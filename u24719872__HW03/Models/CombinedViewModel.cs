using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace u24719872__HW03.Models
{
    public class CombinedViewModel
    {
       public IEnumerable<staffs> staff {  get; set; }
       public IEnumerable<customers> customer { get; set; }
       public IEnumerable<products> product { get; set; }
       public IEnumerable<brands> brand { get; set; }
       public IEnumerable<categories> category { get; set; }

       public IEnumerable<stores> store { get; set; }
       
        public IEnumerable<staffs> manager { get; set; }

        // STAFF
        public IEnumerable<staffs> StaffList { get; set; }
       

        // CUSTOMER
        public IEnumerable<customers> CustomerList { get; set; }
       

        // PRODUCT
        public IEnumerable<products> ProductList { get; set; }

        //Dropdowns
        public int? SelectedStaffId { get; set; }
        public int? SelectedCustomerId { get; set; }
        public int? SelectedProductId { get; set; }

        //Showing specific items sold by staff or purchased by customer
        public IEnumerable<products> PurchasedProducts { get; set; }
        public IEnumerable<products> SoldProducts { get; set; }
        //Brand and category filters
        public int? BrandFilter { get; set; }
        public int? CategoryFilter { get; set; }

    }
}