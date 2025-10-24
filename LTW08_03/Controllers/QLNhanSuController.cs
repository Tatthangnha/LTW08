using LTW08_03.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;



namespace LTW08_03.Controllers
{
    public class QLNhanSuController : Controller
    {
        // GET: QLNhanSu
        QLNhanSuEntities data = new QLNhanSuEntities();
        public ActionResult Index()
        {
            List<tbl_Employee> ds = data.tbl_Employee.ToList();
            return View(ds);
        }


        public ActionResult Create()
        {
            ViewBag.DeptID = new SelectList(data.tbl_Department.ToList(), "DeptId", "Name");
            List<SelectListItem> genderls = new List<SelectListItem>()
            {
                new SelectListItem { Text = "Nam", Value = "Nam" },
                new SelectListItem { Text = "Nữ", Value = "Nữ" }
            };
            ViewBag.Gender = genderls;
            return View();
        }

        [HttpPost]
        [ValidateInput(false)]
        public ActionResult Create(tbl_Employee emp, HttpPostedFileBase fileupload)
        {
            ViewBag.DeptID = new SelectList(data.tbl_Department.ToList(), "DeptId", "Name");
            List<SelectListItem> genderls = new List<SelectListItem>()
            {
                new SelectListItem { Text = "Nam", Value = "Nam" },
                new SelectListItem { Text = "Nữ", Value = "Nữ" }
            };
            ViewBag.Gender = genderls;
            if (ModelState.IsValid)
            {
                // 1. Xử lý File Upload (Cần thêm using System.IO;)
                if (fileupload != null)
                {
                    var filename = Path.GetFileName(fileupload.FileName);
                    var path = Path.Combine(Server.MapPath("~/Content/Avatar/"), filename); // Giả sử thư mục lưu ảnh NV
                    fileupload.SaveAs(path);

                    // Giả sử Model tbl_Employee có trường ImageName để lưu tên file
                    emp.Avatar = filename;
                }

                // 2. Lưu vào CSDL
                data.tbl_Employee.Add(emp);
                data.SaveChanges();

                return RedirectToAction("Index"); // Chuyển về trang danh sách
            }

            // Nếu có lỗi Validation
            return View(emp);

        }


        public ActionResult Details(int id)
        {
            var details_emp = data.tbl_Employee.Where(m => m.Id == id).First();
            return View(details_emp);
        }


        public ActionResult Delete(int id)
        {
            tbl_Employee emp = data.tbl_Employee.SingleOrDefault(n => n.Id == id);

            return View(emp);
        }
        [HttpPost, ActionName("Delete")]
        public ActionResult Xac_nhan_Delete(int id)
        {
            tbl_Employee emp = data.tbl_Employee.SingleOrDefault(n => n.Id == id);

            data.tbl_Employee.Remove(emp);
            data.SaveChanges();
            return RedirectToAction("Index");
        }


        public ActionResult Edit(int id)
        {
            tbl_Employee emp = data.tbl_Employee.SingleOrDefault(n => n.Id == id);
            if (emp == null)
            {
                return HttpNotFound(); // Trả về lỗi 404 nếu không tìm thấy nhân viên
            }

            ViewBag.DeptId = new SelectList(data.tbl_Department.ToList(), "DeptId", "Name", emp.DeptId);

            List<SelectListItem> genderList = new List<SelectListItem>()
    {
        new SelectListItem { Text = "Nam", Value = "Nam" },
        new SelectListItem { Text = "Nữ", Value = "Nữ" }
    };
            ViewBag.Gender = new SelectList(genderList, "Value", "Text", emp.Gender);

            return View(emp);
        }

        // ----------------------------------------------------------------------
        // Action POST: Xử lý cập nhật dữ liệu (Đổi tên thành Edit để khớp với GET)
        // ----------------------------------------------------------------------
        [HttpPost]
        [ValidateInput(false)]
        public ActionResult Edit(tbl_Employee employee, HttpPostedFileBase fileUpload) // Đã đổi tên thành Edit
        {
            // 1. Lấy lại nhân viên gốc từ CSDL
            tbl_Employee empGoc = data.tbl_Employee.SingleOrDefault(n => n.Id == employee.Id);

            // 2. PHẢI set lại ViewBag trước khi return View() (khi có lỗi)
            ViewBag.DeptId = new SelectList(data.tbl_Department.ToList(), "DeptId", "Name", employee.DeptId);
            List<SelectListItem> genderList = new List<SelectListItem>()
    {
        new SelectListItem { Text = "Nam", Value = "Nam" },
        new SelectListItem { Text = "Nữ", Value = "Nữ" }
    };
            ViewBag.Gender = new SelectList(genderList, "Value", "Text", employee.Gender);

            // Kiểm tra tính hợp lệ và sự tồn tại của nhân viên
            if (ModelState.IsValid && empGoc != null)
            {
                // 3. Xử lý File Upload (Chỉ cập nhật ảnh nếu người dùng chọn file mới)
                if (fileUpload != null)
                {
                    var filename = Path.GetFileName(fileUpload.FileName);
                    var path = Path.Combine(Server.MapPath("~/Content/Avatar/"), filename);

                    // Lưu ý: Cân nhắc xóa file cũ nếu cần

                    fileUpload.SaveAs(path);
                    empGoc.Avatar = filename;
                }

                // 4. Cập nhật các trường dữ liệu
                // Dùng UpdateModel(empGoc) hoặc gán thủ công để tránh ghi đè các trường ẩn:
                // UpdateModel(empGoc);

                // Hoặc gán thủ công:
                empGoc.Name = employee.Name;
                empGoc.Gender = employee.Gender;
                empGoc.City = employee.City;
                empGoc.DeptId = employee.DeptId;

                // Lưu CSDL
                data.SaveChanges();

                return RedirectToAction("Index");
            }

            // Nếu ModelState không hợp lệ hoặc không tìm thấy nhân viên
            return View(employee);
        }

        // cần thêm để dùng Include()

        // Trong QLNhanSuController.cs

        public ActionResult BangEmployeeDepartment()
        {
            var employeesData = data.tbl_Employee.ToList()
                .Select(e => new Employee_DeparmentViewModel
                {
                    Id = e.Id,
                    Name = e.Name,
                    Gender = e.Gender,
                    City = e.City,
                    Avatar = e.Avatar,

                    // CẬP NHẬT: Ánh xạ Mã Phòng Ban
                    DeptId = e.DeptId,

                    // Sử dụng Navigation Property để lấy Tên Phòng Ban
                    DepartmentName = e.tbl_Department?.Name ?? "N/A"

                }).ToList();

            return View(employeesData);
        }

        // Trong QLNhanSuController.cs

        // GET: /QLNhanSu/SidebarDept
        public ActionResult SidebarDept()
        {
            // Lấy danh sách các phòng ban (Chủ đề)
            var departments = data.tbl_Department.ToList();

            // Trả về Partial View
            return PartialView("_SidebarDeptPartial", departments);
        }

        // GET: /QLNhanSu/ShowEmplParameter/1 (ví dụ: DeptId = 1)
        public ActionResult ShowEmplParameter(int? id) // Sử dụng int? để xử lý trường hợp không truyền DeptId
        {
            // Lấy danh sách nhân viên
            var employees = data.tbl_Employee.AsQueryable();

            if (id.HasValue)
            {
                // Lọc theo DeptId nếu DeptId được truyền
                employees = employees.Where(e => e.DeptId == id.Value);

                // Lấy tên phòng ban để hiển thị trên trang
                ViewBag.DepartmentName = data.tbl_Department.SingleOrDefault(d => d.DeptId == id.Value)?.Name ?? "Tất cả nhân viên";
            }
            else
            {
                ViewBag.DepartmentName = "Tất cả nhân viên";
            }

            // Vẫn sử dụng ViewModel đã tạo trước đó để giữ tính nhất quán
            var employeesData = employees.ToList()
                .Select(e => new Employee_DeparmentViewModel
                {
                    Id = e.Id,
                    Name = e.Name,
                    Gender = e.Gender,
                    City = e.City,
                    Avatar = e.Avatar,
                    DeptId = e.DeptId,
                    DepartmentName = e.tbl_Department?.Name ?? "N/A"
                }).ToList();

            return View(employeesData);
        }

    }
}