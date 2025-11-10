using _24dh113630_LTW.Models; // Cần để dùng class 'Product'
using PagedList; // Cần để dùng IPagedList
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

// Đảm bảo namespace này khớp với dự án của bạn
namespace _24dh113630_LTW.Models.ViewModel
{
    public class HomeProductVM
    {
        // Tiêu chí để search
        public string SearchTerm { get; set; }

        // Các thuộc tính hỗ trợ phân trang
        public int PageNumber { get; set; }
        public int PageSize { get; set; } = 10; // Slide ghi 10

        // danh sách sản phẩm nổi bật (bán chạy)
        public List<Product> FeaturedProducts { get; set; }

        // danh sách sản phẩm mới (bán ít/mới) đã phân trang
        public IPagedList<Product> NewProducts { get; set; }
    }
}