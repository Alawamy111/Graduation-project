using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RealEstateProject.Data;
using RealEstateProject.Models;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace RealEstateProject.Controllers
{
    [Authorize(Roles = "Admin")]
    [Route("Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Dashboard
        [HttpGet("")]
        public IActionResult Index() => RedirectToAction(nameof(Dashboard));

        [HttpGet("Dashboard")]
        public async Task<IActionResult> Dashboard()
        {
            ViewBag.TotalUsers = await _context.Users.CountAsync();
            ViewBag.TotalProperties = await _context.Properties.CountAsync();
            ViewBag.TotalApproved = await _context.Properties.CountAsync(p => p.IsApproved);
            ViewBag.TotalPending = await _context.Properties.CountAsync(p => !p.IsApproved);

            return View("~/Views/Admin/Dashboard.cshtml");
        }

        // إدارة المستخدمين
        [HttpGet("ManageUsers")]
        public async Task<IActionResult> ManageUsers()
        {
            var users = await _context.Users.ToListAsync();
            return View("~/Views/Admin/ManageUsers.cshtml", users);
        }

        // إدارة العقارات
        [HttpGet("ManageProperties")]
        public async Task<IActionResult> ManageProperties()
        {
            var properties = await _context.Properties
                .Include(p => p.PropertyImages)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();

            return View("~/Views/Admin/ManageProperties.cshtml", properties);
        }

        // =====================================================
        //  ✔ دالة الموافقة على العقار
        // =====================================================
        [HttpPost("ApproveProperty/{id}")]
        public async Task<IActionResult> ApproveProperty(Guid id)
        {
            var property = await _context.Properties
                .FirstOrDefaultAsync(p => p.PropertyId == id);

            if (property == null)
                return NotFound();

            property.IsApproved = true;
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "✔ تم اعتماد العقار بنجاح.";

            return RedirectToAction("ManageProperties");
        }

        // =====================================================
        //  🗑 دالة حذف العقار
        // =====================================================
        [HttpPost("DeleteProperty/{id}")]
        public async Task<IActionResult> DeleteProperty(Guid id)
        {
            var property = await _context.Properties
                .Include(p => p.PropertyImages)
                .FirstOrDefaultAsync(p => p.PropertyId == id);

            if (property == null)
                return NotFound();

            // حذف الصور من السيرفر
            foreach (var img in property.PropertyImages)
            {
                var path = Path.Combine("wwwroot", img.ImageUrl.TrimStart('/'));

                if (System.IO.File.Exists(path))
                    System.IO.File.Delete(path);
            }

            _context.Properties.Remove(property);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "🗑 تم حذف العقار بنجاح.";

            return RedirectToAction("ManageProperties");
        }

        // إعدادات ولوحات أخرى
        [HttpGet("Reports")]
        public IActionResult Reports() => View("~/Views/Admin/Reports.cshtml");

        [HttpGet("Settings")]
        public IActionResult Settings() => View("~/Views/Admin/Settings.cshtml");
    }
}