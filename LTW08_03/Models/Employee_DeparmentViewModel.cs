using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LTW08_03.Models
{
    public class Employee_DeparmentViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Gender { get; set; }
        public string City { get; set; }
        public string Avatar { get; set; }
        public string DepartmentName { get; set; }

        // THUỘC TÍNH MỚI ĐÃ THÊM
        public int? DeptId { get; set; } // Sử dụng int? (Nullable int)
    }
}