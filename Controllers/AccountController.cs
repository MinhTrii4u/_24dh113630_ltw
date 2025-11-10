using _24dh113630_LTW.Models;
using _24dh113630_LTW.Models.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security; // THÊM MỚI: Thư viện để dùng FormsAuthentication

namespace _24dh113630_LTW.Controllers
{
    public class AccountController : Controller
    {
        private MyStoreEntities db = new MyStoreEntities();

        // GET: Account/Register
        public ActionResult Register()
        {
            return View();
        }

        // POST: Account/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register(RegisterVM model)
        {
            if (ModelState.IsValid)
            {
                var existingUser = db.Users.SingleOrDefault(u => u.Username == model.Username);
                if (existingUser != null)
                {
                    ModelState.AddModelError("Username", "Tên đăng nhập này đã tồn tại!");
                    return View(model);
                }

                User newUser = new User();
                newUser.Username = model.Username;
                newUser.Password = model.Password; // Nên mã hóa mật khẩu
                newUser.UserRole = "Customer";

                db.Users.Add(newUser);

                Customer newCustomer = new Customer();
                newCustomer.CustomerName = model.CustomerName;
                newCustomer.CustomerEmail = model.CustomerEmail;
                newCustomer.CustomerPhone = model.CustomerPhone;
                newCustomer.CustomerAddress = model.CustomerAddress;
                newCustomer.Username = model.Username;

                db.Customers.Add(newCustomer);

                db.SaveChanges();

                return RedirectToAction("Index", "Home");
            }

            return View(model);
        }

        // ===============================================
        // == THÊM MỚI CHỨC NĂNG LOGIN TỪ ĐÂY ==
        // ===============================================

        // GET: Account/Login
        public ActionResult Login()
        {
            return View();
        }

        // POST: Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(LoginVM model)
        {
            if (ModelState.IsValid)
            {
                // Tìm user khớp Username, Password VÀ phải là Customer
                var user = db.Users.SingleOrDefault(u => u.Username == model.Username
                                                    && u.Password == model.Password
                                                    && u.UserRole == "Customer");

                if (user != null)
                {
                    // Đăng nhập thành công

                    // 1. Lưu trạng thái đăng nhập vào Session
                    Session["Username"] = user.Username;
                    Session["UserRole"] = user.UserRole;

                    // 2. Lưu thông tin xác thực vào Cookie
                    FormsAuthentication.SetAuthCookie(user.Username, false); // false = không lưu cookie vĩnh viễn

                    // 3. Chuyển hướng về trang chủ
                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    // Đăng nhập thất bại
                    ModelState.AddModelError("", "Tên đăng nhập hoặc mật khẩu không đúng.");
                }
            }

            // Nếu model không hợp lệ (ví dụ: bỏ trống) hoặc đăng nhập sai, trả về View
            return View(model);
        }

        // GET: Account/Logout
        public ActionResult Logout()
        {
            // Xóa Session
            Session.Clear();

            // Xóa Cookie xác thực
            FormsAuthentication.SignOut();

            // Chuyển về trang chủ
            return RedirectToAction("Index", "Home");
        }
    }
}