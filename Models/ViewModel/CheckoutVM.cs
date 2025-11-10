using _24dh113630_LTW.Models; // Cần để dùng 'OrderDetail'
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations; // Cần để dùng [Display]
using System.Linq;
using System.Web;

// Đảm bảo namespace này khớp với dự án của bạn
namespace _24dh113630_LTW.Models.ViewModel
{
    public class CheckoutVM
    {
        // Danh sách các món hàng trong giỏ
        public List<CartItem> CartItems { get; set; }

        // Thông tin Khách hàng
        public int CustomerID { get; set; }
        public string Username { get; set; }

        // Thông tin Đơn hàng (Order)
        [Display(Name = "Ngày đặt hàng")]
        public System.DateTime OrderDate { get; set; }

        [Display(Name = "Tổng giá trị")]
        public decimal TotalAmount { get; set; }

        [Display(Name = "Trạng thái thanh toán")]
        public string PaymentStatus { get; set; }

        [Display(Name = "Phương thức thanh toán")]
        public string PaymentMethod { get; set; }

        [Display(Name = "Phương thức giao hàng")]
        public string ShippingMethod { get; set; }

        [Display(Name = "Địa chỉ giao hàng")]
        public string ShippingAddress { get; set; }

        // Chi tiết đơn hàng
        public List<OrderDetail> OrderDetails { get; set; }
    }
}