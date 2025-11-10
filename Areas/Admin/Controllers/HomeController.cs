using _24dh113630_LTW.Models; // Cần cho MyStoreEntities, Product
using _24dh113630_LTW.Models.ViewModel; // Cần cho HomeProductVM
using PagedList; // Cần cho ToPagedList
using System;
using System.Collections.Generic;
using System.Data.Entity; // Cần cho .Include()
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace _24dh113630_LTW.Controllers
{
    public class HomeController : Controller
    {
        // 1. Khởi tạo db context
        private MyStoreEntities db = new MyStoreEntities();

        // 2. Sửa lại toàn bộ Action Index
        // GET: Home/Index
        public ActionResult Index(string searchTerm, int? page)
        {
            // Khởi tạo ViewModel
            var model = new HomeProductVM();

            // Lấy tất cả sản phẩm
            var products = db.Products.Include(p => p.Category).AsQueryable();

            // Tìm kiếm sản phẩm (nếu có searchTerm)
            if (!string.IsNullOrEmpty(searchTerm))
            {
                products = products.Where(p =>
                    p.ProductName.Contains(searchTerm) ||
                    p.ProductDescription.Contains(searchTerm) ||
                    p.Category.CategoryName.Contains(searchTerm)
                );
                model.SearchTerm = searchTerm;
            }

            // Phân trang
            int pageNumber = (page ?? 1);
            int pageSize = 6; // Slide nói 6 sản phẩm/trang
            model.PageSize = pageSize;
            model.PageNumber = pageNumber;

            // Lấy top 10 sản phẩm bán chạy nhất (FeaturedProducts)
            model.FeaturedProducts = products
                .OrderByDescending(p => p.OrderDetails.Count()) // Sắp xếp theo số lượng đã bán
                .Take(10)
                .ToList();

            // Lấy 20 sản phẩm bán ít nhất và phân trang (NewProducts)
            model.NewProducts = products
                .OrderBy(p => p.OrderDetails.Count()) // Sắp xếp theo số lượng đã bán (tăng dần)
                .Take(20) // Lấy 20 sản phẩm
                .ToPagedList(pageNumber, pageSize); // Phân trang 20 sản phẩm đó

            // Trả về View với ViewModel
            return View(model);
        }


        // Các Action About và Contact giữ nguyên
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
    }
}