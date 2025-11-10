using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace _24dh113630_LTW.Models.ViewModel
{
    public class CategoryStatisticVM
    {
        // Dùng để hiển thị "LOẠI HÀNG"
        public string CategoryName { get; set; }

        // Dùng để hiển thị "SỐ LƯỢNG" (số lượng sản phẩm trong danh mục đó)
        public int ProductCount { get; set; }

        // Dùng để hiển thị "GIÁ CAO NHẤT"
        public decimal MaxPrice { get; set; }

        // Dùng để hiển thị "GIÁ THẤP NHẤT"
        public decimal MinPrice { get; set; }

        // Dùng để hiển thị "GIÁ TRUNG BÌNH"
        public decimal AvgPrice { get; set; }
    }
}