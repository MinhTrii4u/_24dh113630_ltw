using PagedList; // Thư viện phân trang
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using _24dh113630_LTW.Models; // <--- THÊM DÒNG NÀY ĐỂ SỬA LỖI

namespace _24dh113630_LTW.Models.ViewModel
{
    public class ProductSearchVM
    {
        // Tiêu chí tìm kiếm
        public string SearchTerm { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public string SortOrder { get; set; }

        // Thông tin phân trang
        public int PageNumber { get; set; }
        public int PageSize { get; set; }

        // Danh sách sản phẩm (đã phân trang)
        // Lỗi sẽ hết ở dòng này
        public IPagedList<Product> Products { get; set; }
    }
}