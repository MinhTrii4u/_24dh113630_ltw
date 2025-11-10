using _24dh113630_LTW.Models;
using _24dh113630_LTW.Models.ViewModel;
using System;
using System.Collections.Generic;
using System.Data.Entity; // Cần để dùng .Include()
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace _24dh113630_LTW.Controllers
{
    public class OrderController : Controller
    {
        private MyStoreEntities db = new MyStoreEntities();

        // GET: Order/Checkout
        [Authorize] // Bắt buộc đăng nhập mới cho Checkout
        public ActionResult Checkout()
        {
            // Lấy giỏ hàng từ Session
            var cart = Session["Cart"] as List<CartItem>;
            if (cart == null || !cart.Any())
            {
                // Nếu giỏ hàng rỗng, quay về trang chủ
                return RedirectToAction("Index", "Home");
            }

            // Lấy thông tin người dùng đã đăng nhập
            var user = db.Users.SingleOrDefault(u => u.Username == User.Identity.Name);
            if (user == null)
            {
                // (Dù đã có [Authorize], check lại cho chắc)
                return RedirectToAction("Login", "Account");
            }

            // Lấy thông tin khách hàng từ user
            var customer = db.Customers.SingleOrDefault(c => c.Username == user.Username);
            if (customer == null)
            {
                return RedirectToAction("Login", "Account");
            }

            // Tạo CheckoutVM
            var model = new CheckoutVM
            {
                CartItems = cart,
                TotalAmount = cart.Sum(item => item.TotalPrice),
                CustomerID = customer.CustomerID,
                Username = customer.Username,
                // Lấy địa chỉ mặc định từ tài khoản
                ShippingAddress = customer.CustomerAddress
            };

            return View(model);
        }

        // POST: Order/Checkout
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public ActionResult Checkout(CheckoutVM model)
        {
            var cart = Session["Cart"] as List<CartItem>;
            if (cart == null || !cart.Any())
            {
                return RedirectToAction("Index", "Home");
            }

            // Lấy thông tin user/customer
            var user = db.Users.SingleOrDefault(u => u.Username == User.Identity.Name);
            var customer = db.Customers.SingleOrDefault(c => c.Username == user.Username);

            if (!ModelState.IsValid)
            {
                // Nếu model không hợp lệ, gán lại CartItems (vì nó không được post về)
                model.CartItems = cart;
                return View(model);
            }

            // Xử lý logic thanh toán PayPal (theo slide)
            if (model.PaymentMethod == "PayPal")
            {
                // Chuyển hướng qua PaypalController (Phần 5 - Optional)
                // return RedirectToAction("PaymentWithPaypal", "Paypal", model);
                // Tạm thời báo lỗi nếu chọn PayPal mà chưa code
                ModelState.AddModelError("", "Chức năng thanh toán PayPal chưa được hỗ trợ.");
                model.CartItems = cart;
                return View(model);
            }

            // Xử lý logic thanh toán thường
            string paymentStatus = "Chưa thanh toán";
            switch (model.PaymentMethod)
            {
                case "Tiền mặt":
                    paymentStatus = "Thanh toán tiền mặt";
                    break;
                //... (các trường hợp khác)
                default:
                    paymentStatus = "Chưa thanh toán";
                    break;
            }

            // Tạo đối tượng Order mới
            Order newOrder = new Order
            {
                CustomerID = customer.CustomerID,
                OrderDate = DateTime.Now,
                TotalAmount = cart.Sum(item => item.TotalPrice),
                PaymentMethod = model.PaymentMethod,
                DeliveryMethod = model.ShippingMethod,
                ShippingAddress = model.ShippingAddress,
                PaymentStatus = paymentStatus,
                OrderDetails = new List<OrderDetail>()
            };

            // Thêm OrderDetails từ giỏ hàng
            foreach (var item in cart)
            {
                OrderDetail detail = new OrderDetail
                {
                    ProductID = item.ProductID,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice
                    // TotalPrice (cột tự tính) sẽ được CSDL tự động thêm vào
                };
                newOrder.OrderDetails.Add(detail);
            }

            // Lưu vào CSDL
            db.Orders.Add(newOrder);
            db.SaveChanges();

            // Xóa giỏ hàng
            Session["Cart"] = null;

            // Chuyển đến trang Xác nhận, gửi kèm ID của đơn hàng vừa tạo
            return RedirectToAction("OrderSuccess", new { id = newOrder.OrderID });
        }

        // GET: Order/OrderSuccess
        public ActionResult OrderSuccess(int id)
        {
            // Lấy đơn hàng vừa tạo (kèm theo chi tiết sản phẩm)
            var order = db.Orders.Include(o => o.OrderDetails.Select(d => d.Product))
                                 .SingleOrDefault(o => o.OrderID == id);

            if (order == null)
            {
                return HttpNotFound();
            }

            return View(order);
        }

        // GET: Order/MyOrder (Lịch sử mua hàng)
        [Authorize]
        public ActionResult MyOrder()
        {
            // Lấy thông tin user đã đăng nhập
            var user = db.Users.SingleOrDefault(u => u.Username == User.Identity.Name);
            // Lấy customer
            var customer = db.Customers.SingleOrDefault(c => c.Username == user.Username);

            // Lấy danh sách đơn hàng của customer đó
            var orders = db.Orders.Where(o => o.CustomerID == customer.CustomerID)
                                .OrderByDescending(o => o.OrderDate)
                                .ToList();
            return View(orders);
        }
    }
}