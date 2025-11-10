using Microsoft.AspNetCore.Mvc;
using System.IO;
using System.Linq;
using Microsoft.AspNetCore.Http;
using FinalLabWeb.Models;

namespace FinalLabWeb.Attributes
{
    public class StaffController : Controller
    {
        private readonly AppDbContext _context;

        public StaffController(AppDbContext context)
        {
            _context = context;
        }

        // GET: /Staff/
        public IActionResult Index()
        {
            var staffList = _context.Staffs.ToList();
            return View(staffList);
        }

        // GET: /Staff/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Staff/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Staff staff, IFormFile photo)
        {
            if (ModelState.IsValid)
            {
                if (photo != null && photo.Length > 0)
                {
                    var uploadsPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");
                    if (!Directory.Exists(uploadsPath))
                        Directory.CreateDirectory(uploadsPath);

                    var fileName = Path.GetFileName(photo.FileName);
                    var filePath = Path.Combine(uploadsPath, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        photo.CopyTo(stream);
                    }

                    staff.PhotoPath = "/uploads/" + fileName;
                }

                _context.Staffs.Add(staff);
                _context.SaveChanges();

                TempData["SuccessMessage"] = "Staff added successfully!";
                return RedirectToAction("Index");
            }
            return View(staff);
        }

        // GET: /Staff/Details/{id}
        public IActionResult Details(int id)
        {
            var staff = _context.Staffs.FirstOrDefault(s => s.Id == id);
            if (staff == null)
                return NotFound();

            return View(staff);
        }
    }
}
