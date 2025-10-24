using LTW08_02.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace LTW08_02.Controllers
{
    public class QLBanSachController : Controller
    {
        // GET: QLBanSach
        QuanLyBanSachEntities data = new QuanLyBanSachEntities();   
        public ActionResult Index()
        {
            List<Sach> ds = data.Saches.ToList();
            return View(ds);
        }

        public ActionResult Create()
        {
            ViewBag.MaChuDe = new SelectList(data.ChuDes.ToList(), "MaChuDe", "TenChuDe");
            return View();
        }

        [HttpPost]
        public ActionResult Create(Sach s, HttpPostedFileBase fileupload)
        {
            //luu ten file
            s.AnhBia = fileupload.FileName;

            //luu file vào HinhAnhSP
            fileupload.SaveAs(Server.MapPath("/Content/HinhAnhSP/" + fileupload.FileName));
            data.Saches.Add(s);
            data.SaveChanges();
            return RedirectToAction("Index");
        }

        public ActionResult Details(int id)
        {
            Sach sach = data.Saches.SingleOrDefault(n => n.MaSach == id);
            ViewBag.MaSach = sach.MaSach;
            if (sach == null)
            {
                Response.StatusCode = 404;
                return null;
            }
            return View(sach);
        }

        public ActionResult Delete(int id)
        {
            Sach sach = data.Saches.SingleOrDefault(n => n.MaSach == id);
            ViewBag.MaSach = sach.MaSach;
            if (sach == null)
            {
                Response.StatusCode = 404;
                return null;
            }
            return View(sach);

        }

        [HttpPost, ActionName("Delete")]
        public ActionResult Xac_Nhan_Delete(int id)
        {
            Sach sach = data.Saches.SingleOrDefault(n => n.MaSach == id);
            ViewBag.MaSach = sach.MaSach;
            if (sach == null)
            {
                Response.StatusCode = 404;
                return null;
            }
            data.Saches.Remove(sach);
            data.SaveChanges();
            return RedirectToAction("Index");
        }

        public ActionResult Edit(int id)
        {
            // 1. Lấy đối tượng sách theo Mã
            Sach sach = data.Saches.SingleOrDefault(n => n.MaSach == id);

            if (sach == null)
            {
                Response.StatusCode = 404;
                return HttpNotFound(); // Dùng HttpNotFound() thay vì return null;
            }

            // 2. Chuẩn bị dữ liệu cho DropDownLists
            // Đảm bảo chọn sẵn giá trị hiện tại của sách (sach.MaChuDe)
            ViewBag.MaChuDe = new SelectList(
                data.ChuDes.ToList(),
                "MaChuDe",
                "TenChuDe",
                sach.MaChuDe // Giá trị được chọn sẵn
            );

            // *Lưu ý: Nếu bạn có DropDownList cho Nhà xuất bản (NXB), bạn cũng phải thêm nó ở đây.*
            // Ví dụ:
            // ViewBag.MaNXB = new SelectList(data.NhaXuatBans.ToList(), "MaNXB", "TenNXB", sach.MaNXB);

            return View(sach);
        }

        // Action POST: Xử lý lưu thông tin sách đã sửa
        [HttpPost]
        [ValidateInput(false)]
        public ActionResult Edit(Sach newSach, HttpPostedFileBase fileUpload)
        {
            // 1. Lấy lại sách gốc từ CSDL để cập nhật (LINQ to SQL)
            Sach sachGoc = data.Saches.SingleOrDefault(n => n.MaSach == newSach.MaSach);

            // 2. PHẢI set lại ViewBag trước khi return View() để tránh lỗi DropDownList
            ViewBag.MaChuDe = new SelectList(data.ChuDes.ToList(), "MaChuDe", "TenChuDe", newSach.MaChuDe);
            // ViewBag.MaNXB = new SelectList(data.NhaXuatBans.ToList(), "MaNXB", "TenNXB", newSach.MaNXB);

            // Kiểm tra tính hợp lệ và sự tồn tại của sách
            if (sachGoc == null)
            {
                return HttpNotFound();
            }

            if (ModelState.IsValid)
            {
                // 3. Xử lý File Upload (Chỉ cập nhật ảnh nếu người dùng chọn file mới)
                if (fileUpload != null)
                {
                    var filename = Path.GetFileName(fileUpload.FileName);
                    var path = Path.Combine(Server.MapPath("~/Content/HinhAnhSP/"), filename);

                    // Tùy chọn: Xử lý nếu file đã tồn tại hoặc xóa file cũ (chưa làm ở đây)

                    fileUpload.SaveAs(path);
                    sachGoc.AnhBia = filename; // Cập nhật tên ảnh mới
                }
                // Nếu fileUpload == null, sachGoc.AnhBia sẽ giữ giá trị cũ.

                // 4. Cập nhật các trường dữ liệu
                // Cập nhật các trường từ newSach sang sachGoc.
                sachGoc.TenSach = newSach.TenSach; // Giả sử bạn có trường TenSach
                sachGoc.GiaBan = newSach.GiaBan;   // Giả sử bạn có trường GiaBan
                sachGoc.MoTa = newSach.MoTa;
                sachGoc.NgayCapNhat = DateTime.Now; // Cập nhật ngày
                sachGoc.MaChuDe = newSach.MaChuDe;
                // sachGoc.MaNXB = newSach.MaNXB; // Nếu có trường NXB

                // Update Model và lưu vào CSDL (LINQ to SQL)
                data.SaveChanges();

                return RedirectToAction("Index");
            }

            // Nếu ModelState không hợp lệ, trả về View với dữ liệu đã nhập
            return View(newSach);
        }
    }
}