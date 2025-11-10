using _24dh113630_LTW.Models;
using _24dh113630_LTW.Models.ViewModel;
using PagedList;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace _24dh113630_LTW.Controllers
{
    public class HomeController : Controller
    {
        private MyStoreEntities db = new MyStoreEntities();

        // GET: Home/Index
        public ActionResult Index(string searchTerm, int? page)
        {
            var model = new HomeProductVM();

            var products = db.Products
                .Include(p => p.Category)
                .Include(p => p.OrderDetails)
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchTerm))
            {
                products = products.Where(p =>
                    p.ProductName.Contains(searchTerm) ||
                    p.ProductDescription.Contains(searchTerm) ||
                    p.Category.CategoryName.Contains(searchTerm)
                );
                model.SearchTerm = searchTerm;
            }

            int pageNumber = (page ?? 1);
            int pageSize = 6;
            model.PageSize = pageSize;
            model.PageNumber = pageNumber;

            model.FeaturedProducts = products
                .OrderByDescending(p => p.OrderDetails.Count())
                .Take(10)
                .ToList();

            model.NewProducts = products
                .OrderBy(p => p.OrderDetails.Count())
                .Take(20)
                .ToPagedList(pageNumber, pageSize);

            return View(model);
        }

        // CHỈ CÓ MỘT HÀM ABOUT()
        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";
            return View();
        }

        // CHỈ CÓ MỘT HÀM CONTACT()
        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";
            return View();
        }
    }
}