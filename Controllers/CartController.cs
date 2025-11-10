using _24dh113630_LTW.Models;
using _24dh113630_LTW.Models.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace _24dh113630_LTW.Controllers
{
    public class CartController : Controller
    {
        // 1. Khởi tạo db context
        private MyStoreEntities db = new MyStoreEntities();

        // 2. Hàm lấy dịch vụ giỏ hàng (từ slide)
        private CartService GetCartService()
        {
            return new CartService(Session);
        }

        // GET: Cart/Index
        // Hiển thị giỏ hàng
        public ActionResult Index()
        {
            var cart = GetCartService().GetCart();
            return View(cart);
        }

        // GET: Cart/AddToCart
        // Thêm sản phẩm vào giỏ
        public ActionResult AddToCart(int id, int quantity = 1)
        {
            // Tìm sản phẩm trong DB
            var product = db.Products.Find(id);

            if (product != null)
            {
                var cartService = GetCartService();
                // Sửa lại logic AddItem cho đúng với Cart.cs
                cartService.GetCart().AddItem(product.ProductID, product.ProductName, product.ProductImage, product.ProductPrice, quantity);
            }

            // Quay về trang giỏ hàng
            return RedirectToAction("Index");
        }

        // GET: Cart/RemoveFromCart
        // Xóa sản phẩm khỏi giỏ
        public ActionResult RemoveFromCart(int id)
        {
            var cartService = GetCartService();
            cartService.GetCart().RemoveAll(id);
            return RedirectToAction("Index");
        }

        // GET: Cart/ClearCart
        // Làm trống giỏ hàng
        public ActionResult ClearCart()
        {
            GetCartService().ClearCart();
            return RedirectToAction("Index");
        }

        // POST: Cart/UpdateQuantity
        // Cập nhật số lượng
        [HttpPost]
        public ActionResult UpdateQuantity(int id, int quantity)
        {
            if (quantity > 0)
            {
                var cartService = GetCartService();
                cartService.GetCart().UpdateQuantity(id, quantity);
            }
            // Quay về trang giỏ hàng
            return RedirectToAction("Index");
        }
    }
}