using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RealEstateProject.Data;
using RealEstateProject.Models;
using RealEstateSystem.Models.ViewModels;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace RealEstateProject.Controllers
{
    [Authorize(Roles = "User")]
    [Route("User")]
    public class UserController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;
        private readonly UserManager<ApplicationUser> _userManager;

        public UserController(ApplicationDbContext context, IWebHostEnvironment env, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _env = env;
            _userManager = userManager;
        }

        // =============================
        //     الصفحة الرئيسية للمستخدم
        // =============================
        [HttpGet("Home")]
        public async Task<IActionResult> Home(PropertySearchVm vm)
        {
            var query = _context.Properties
                .Include(p => p.PropertyImages)
                .AsNoTracking()
                .Where(p => p.IsApproved)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(vm.Keyword))
            {
                query = query.Where(p =>
                    p.Title.Contains(vm.Keyword) ||
                    p.Description.Contains(vm.Keyword) ||
                    p.City.Contains(vm.Keyword));
            }

            if (!string.IsNullOrWhiteSpace(vm.City))
                query = query.Where(p => p.City.Contains(vm.City));

            if (!string.IsNullOrWhiteSpace(vm.PropertyType))
                query = query.Where(p => p.PropertyType == vm.PropertyType);

            vm.Results = await query
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();

            return View("~/Views/User/Home.cshtml", vm);
        }

        // =============================
        //     عقاراتي (عقارات المستخدم الحالي)
        // =============================
        [HttpGet("Properties")]
        public async Task<IActionResult> Properties()
        {
            var userId = _userManager.GetUserId(User);

            var properties = await _context.Properties
                .Include(p => p.PropertyImages)
                .Where(p => p.UserId == userId)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();

            return View("~/Views/User/Properties.cshtml", properties);
        }

        // =============================
        //     كل العقارات المعتمدة (للتصفّح)
        // =============================
        //[HttpGet("PropertiesList")]
        //public async Task<IActionResult> PropertiesList()
        //{
        //    var properties = await _context.Properties
        //        .Include(p => p.PropertyImages)
        //        .Where(p => p.IsApproved == true)
        //        .OrderByDescending(p => p.CreatedAt)
        //        .ToListAsync();

        //    return View("~/Views/User/PropertiesList.cshtml", properties);
        //}

        // =============================
        //     تفاصيل عقار
        // =============================
        [HttpGet("PropertyDetails/{id}")]
        public async Task<IActionResult> PropertyDetails(Guid id)
        {
            var userId = _userManager.GetUserId(User);

            var property = await _context.Properties
                .Include(p => p.PropertyImages)
                .Include(p => p.User)
                .FirstOrDefaultAsync(p => p.PropertyId == id);

            if (property == null)
                return NotFound();

            // هل هذا العقار في المفضلة عند المستخدم الحالي؟
            ViewBag.IsFavorite = await _context.Favorites
                .AnyAsync(f => f.PropertyId == id && f.UserId == userId);

            return View("~/Views/User/PropertyDetails.cshtml", property);
        }

        // =============================
        //         قائمة المفضلة
        // =============================
        [HttpGet("Favorites")]
        public async Task<IActionResult> Favorites()
        {
            var userId = _userManager.GetUserId(User);

            var favorites = await _context.Favorites
                .Include(f => f.Property)
                    .ThenInclude(p => p.PropertyImages)
                .Where(f => f.UserId == userId)
                .Select(f => f.Property)
                .ToListAsync();

            return View("~/Views/User/Favorites.cshtml", favorites);
        }

        // ===============================
        //     إضافة إلى المفضلة
        // ===============================
        [HttpPost("AddToFavorites")]
        public async Task<IActionResult> AddToFavorites(Guid propertyId)
        {
            var userId = _userManager.GetUserId(User);

            var exists = await _context.Favorites
                .AnyAsync(f => f.PropertyId == propertyId && f.UserId == userId);

            if (!exists)
            {
                _context.Favorites.Add(new Favorite
                {
                    UserId = userId,
                    PropertyId = propertyId,
                    AddedAt = DateTime.Now
                });
                await _context.SaveChangesAsync();
            }

            TempData["SuccessMessage"] = "تمت الإضافة إلى المفضلة ❤️";
            return RedirectToAction("PropertyDetails", new { id = propertyId });
        }

        // ===============================
        //     إزالة من المفضلة
        // ===============================
        [HttpPost("RemoveFavorite")]
        public async Task<IActionResult> RemoveFavorite(Guid propertyId)
        {
            var userId = _userManager.GetUserId(User);

            var fav = await _context.Favorites
                .FirstOrDefaultAsync(f => f.PropertyId == propertyId && f.UserId == userId);

            if (fav != null)
            {
                _context.Favorites.Remove(fav);
                await _context.SaveChangesAsync();
            }

            TempData["SuccessMessage"] = "تمت الإزالة من المفضلة ❌";
            return RedirectToAction("Favorites");
        }

        // =============================
        //         الملف الشخصي
        // =============================
        [HttpGet("Profile")]
        public async Task<IActionResult> Profile()
        {
            var userId = _userManager.GetUserId(User);

            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null)
                return NotFound();

            return View("~/Views/User/Profile.cshtml", user);
        }

        // =============================
        //         البحث في العقارات
        // =============================
        [HttpGet("Search")]
        public async Task<IActionResult> Search(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                TempData["ErrorMessage"] = "⚠️ الرجاء إدخال كلمة للبحث.";
                return RedirectToAction(nameof(Home));
            }

            var results = await _context.Properties
                .Include(p => p.PropertyImages)
                .Where(p => p.IsApproved &&
                    (p.Title.Contains(query) ||
                     p.City.Contains(query) ||
                     p.Description.Contains(query) ||
                     p.Address.Contains(query)))
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();

            ViewBag.Query = query;
            return View("~/Views/User/SearchResults.cshtml", results);
        }

        // =============================
        //         عرض صور العقار فقط
        // =============================
        [HttpGet("PropertyImages/{id}")]
        public async Task<IActionResult> PropertyImages(Guid id)
        {
            var images = await _context.PropertyImages
                .Where(i => i.PropertyId == id)
                .ToListAsync();

            return View("~/Views/User/PropertyImages.cshtml", images);
        }

        // =============================
        //         صفحة إضافة عقار (GET)
        // =============================
        [HttpGet("AddProperty")]
        public IActionResult AddProperty()
        {
            return View("~/Views/User/AddProperty.cshtml");
        }

        // =============================
        //     تنفيذ إضافة العقار (POST)
        // =============================
        [HttpPost("AddProperty")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddProperty(Property model, List<IFormFile> imageFiles)
        {
            if (!ModelState.IsValid)
                return View("~/Views/User/AddProperty.cshtml", model);

            model.PropertyId = Guid.NewGuid();
            model.CreatedAt = DateTime.Now;
            model.IsApproved = false;
            model.UserId = _userManager.GetUserId(User);

            // ✅ الحقول الجديدة التي أضفناها:
            // model.PropertyType, model.District, model.Rooms, model.Bathrooms, model.HasParking
            // يتم حفظها مباشرة من form كما باقي الحقول

            _context.Properties.Add(model);
            await _context.SaveChangesAsync();

            // حفظ الصور (إذا وجدت)
            if (imageFiles != null && imageFiles.Any())
            {
                string uploadPath = Path.Combine(_env.WebRootPath, "images", "properties");
                Directory.CreateDirectory(uploadPath);

                foreach (var file in imageFiles)
                {
                    string fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);
                    string filePath = Path.Combine(uploadPath, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                        await file.CopyToAsync(stream);

                    _context.PropertyImages.Add(new PropertyImage
                    {
                        PropertyId = model.PropertyId,
                        ImageUrl = "/images/properties/" + fileName,
                        IsMain = false
                    });
                }

                await _context.SaveChangesAsync();
            }

            TempData["SuccessMessage"] = "تم إضافة العقار بنجاح وهو الآن بانتظار موافقة الأدمن.";
            return RedirectToAction("Properties");
        }


        // =============================
        //     صفحة تعديل العقار (GET)
        // =============================
        [HttpGet("EditProperty/{id}")]
        public async Task<IActionResult> EditProperty(Guid id)
        {
            var currentUserId = _userManager.GetUserId(User);

            var property = await _context.Properties
                .Include(p => p.PropertyImages)
                .FirstOrDefaultAsync(p => p.PropertyId == id && p.UserId == currentUserId);

            if (property == null)
                return NotFound();

            return View("~/Views/User/EditProperty.cshtml", property);
        }




        //public IActionResult AdvancedSearch()
        //{
        //    return View();
        //}





     
        // =============================
        //     تنفيذ التعديل (POST)
        // =============================
        [HttpPost("EditProperty/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditProperty(Guid id, Property model, List<IFormFile> imageFiles)
        {
            var currentUserId = _userManager.GetUserId(User);

            if (id != model.PropertyId)
                return BadRequest();

            if (!ModelState.IsValid)
                return View("~/Views/User/EditProperty.cshtml", model);

            var property = await _context.Properties
                .Include(p => p.PropertyImages)
                .FirstOrDefaultAsync(p => p.PropertyId == id && p.UserId == currentUserId);

            if (property == null)
                return NotFound();

            // تحديث الحقول الأساسية
            property.Title = model.Title;
            property.City = model.City;
            property.Address = model.Address;
            property.Description = model.Description;
            property.Price = model.Price;
            property.Area = model.Area;
            property.Latitude = model.Latitude;
            property.Longitude = model.Longitude;

            // ✅ تحديث الحقول الجديدة فقط:
            property.PropertyType = model.PropertyType;
            property.Description = model.Description;
            property.Bedrooms = model.Bedrooms;
            property.Bathrooms = model.Bathrooms;
            property.HasParking = model.HasParking;

            // بعد التعديل يرجع غير معتمد
            property.IsApproved = false;

            // حفظ أي صور جديدة
            if (imageFiles != null && imageFiles.Any())
            {
                string uploadPath = Path.Combine(_env.WebRootPath, "images", "properties");
                Directory.CreateDirectory(uploadPath);

                foreach (var file in imageFiles)
                {
                    string fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);
                    string filePath = Path.Combine(uploadPath, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                        await file.CopyToAsync(stream);

                    _context.PropertyImages.Add(new PropertyImage
                    {
                        PropertyId = property.PropertyId,
                        ImageUrl = "/images/properties/" + fileName,
                        IsMain = false
                    });
                }
            }

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "✅ تم حفظ التعديلات، بانتظار موافقة الأدمن.";
            return RedirectToAction("PropertyDetails", new { id = property.PropertyId });
        }








        // صفحة البحث (Form)
        [HttpGet("AdvancedSearch")]
        public IActionResult AdvancedSearch()
        {
            return View(new PropertySearchVm());
        }


        // نتائج البحث (Action واحدة فقط)
        [HttpGet("SearchResults")]

        public async Task<IActionResult> SearchResults(PropertySearchVm vm)
        {
            // ✅ أهم سطر: عرض المعتمد فقط
            var query = _context.Properties
                .Include(p => p.PropertyImages)
                .AsNoTracking()
                .Where(p => p.IsApproved)
                .AsQueryable();


            // City
            if (!string.IsNullOrWhiteSpace(vm.City))
                query = query.Where(p => p.City.Contains(vm.City));

            // Region
            if (!string.IsNullOrWhiteSpace(vm.Region))
                query = query.Where(p => p.Region.Contains(vm.Region));

            // Title (اختياري)
            if (!string.IsNullOrWhiteSpace(vm.Title))
                query = query.Where(p => p.Title.Contains(vm.Title));

            // Price
            if (vm.MinPrice.HasValue)
                query = query.Where(p => p.Price >= vm.MinPrice.Value);

            if (vm.MaxPrice.HasValue)
                query = query.Where(p => p.Price <= vm.MaxPrice.Value);

            // Area
            if (vm.MinArea.HasValue)
                query = query.Where(p => p.Area >= vm.MinArea.Value);

            if (vm.MaxArea.HasValue)
                query = query.Where(p => p.Area <= vm.MaxArea.Value);

            // PropertyType (حل مشكلة عربي/إنجليزي)
            if (!string.IsNullOrWhiteSpace(vm.PropertyType))
            {
                var t = vm.PropertyType.Trim();

                // ندعم قيم عربية وإنجليزية بدون ما نخرب البحث
                // عدّل الخريطة حسب القيم اللي عندك في DB
                var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
                {
                    ["منزل"] = "House",
                    ["شقة"] = "Apartment",
                    ["أرض"] = "Land",
                    ["فيلا"] = "Villa",
                    ["House"] = "House",
                    ["Apartment"] = "Apartment",
                    ["Land"] = "Land",
                    ["Villa"] = "Villa"
                };

                if (map.TryGetValue(t, out var normalized))
                    query = query.Where(p => p.PropertyType == normalized);
                else
                    query = query.Where(p => p.PropertyType == t);
            }

            // ترتيب: الأحدث أولاً (عدلها حسب جدولك)
            query = query.OrderByDescending(p => p.CreatedAt);

            var results = await query.ToListAsync();

            ViewBag.SearchVm = vm; // نرجّع الفلاتر للعرض
            return View(results);
        }















        //    public IActionResult SearchResults(
        //string keyword,
        //string city,
        //decimal? minPrice,
        //decimal? maxPrice,
        //double? minArea,
        //double? maxArea,
        //string propertyType,   // ✅ جديد
        //string district,       // ✅ جديد
        //int? rooms,            // ✅ جديد
        //int? bathrooms,        // ✅ جديد
        //bool? hasParking,      // ✅ جديد
        //string sort)
        //    {
        //        var properties = _context.Properties
        //            .Include(p => p.PropertyImages)
        //            .AsQueryable();

        //        // كلمة البحث
        //        if (!string.IsNullOrEmpty(keyword))
        //            properties = properties.Where(p => p.Title.Contains(keyword) || p.City.Contains(keyword) || p.Description.Contains(keyword));

        //        // المدينة
        //        if (!string.IsNullOrEmpty(city))
        //            properties = properties.Where(p => p.City.Contains(city));

        //        // السعر
        //        if (minPrice.HasValue) properties = properties.Where(p => p.Price >= minPrice);
        //        if (maxPrice.HasValue) properties = properties.Where(p => p.Price <= maxPrice);

        //        // المساحة
        //        if (minArea.HasValue) properties = properties.Where(p => p.Area >= minArea);
        //        if (maxArea.HasValue) properties = properties.Where(p => p.Area <= maxArea);

        //        // ✅ الفلاتر الجديدة
        //        if (!string.IsNullOrEmpty(propertyType)) properties = properties.Where(p => p.PropertyType == propertyType);
        //        if (!string.IsNullOrEmpty(district)) properties = properties.Where(p => p.Description.Contains(district));
        //        if (rooms.HasValue) properties = properties.Where(p => p.Bedrooms == rooms.Value);
        //        if (bathrooms.HasValue) properties = properties.Where(p => p.Bathrooms == bathrooms.Value);
        //        if (hasParking.HasValue) properties = properties.Where(p => p.HasParking == hasParking.Value);

        //        // الترتيب
        //        switch (sort)
        //        {
        //            case "newest": properties = properties.OrderByDescending(p => p.CreatedAt); break;
        //            case "oldest": properties = properties.OrderBy(p => p.CreatedAt); break;
        //            case "lowprice": properties = properties.OrderBy(p => p.Price); break;
        //            case "highprice": properties = properties.OrderByDescending(p => p.Price); break;
        //            case "bigarea": properties = properties.OrderByDescending(p => p.Area); break;
        //        }

        //        return View(properties.ToList());
        //    }


        // =============================
        //     حذف عقار (GET بسيط)
        // =============================
        [HttpGet("DeleteProperty/{id}")]
        public async Task<IActionResult> DeleteProperty(Guid id)
        {
            var userId = _userManager.GetUserId(User);

            var property = await _context.Properties
                .Include(p => p.PropertyImages)
                .FirstOrDefaultAsync(p => p.PropertyId == id && p.UserId == userId);

            if (property == null)
                return NotFound();

            // حذف الصور من المجلد
            foreach (var img in property.PropertyImages)
            {
                string path = Path.Combine(_env.WebRootPath, img.ImageUrl.TrimStart('/'));
                if (System.IO.File.Exists(path))
                    System.IO.File.Delete(path);
            }

            _context.PropertyImages.RemoveRange(property.PropertyImages);
            _context.Properties.Remove(property);

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "🗑 تم حذف العقار بنجاح.";
            return RedirectToAction("Properties");
        }

        // =====================================================================
        //                          نظام المحادثات 💬
        // =====================================================================

        // 📌 قائمة المحادثات في صفحة Messages
        [HttpGet("Messages")]
        public async Task<IActionResult> Messages()
        {
            var userId = _userManager.GetUserId(User);

            var conversations = await _context.Conversations
                .Include(c => c.User1)
                .Include(c => c.User2)
                .Include(c => c.Messages)
                .Include(c => c.Property)
                    .ThenInclude(p => p.PropertyImages)
                .Where(c => c.User1Id == userId || c.User2Id == userId)
                .OrderByDescending(c => c.Messages.Max(m => (DateTime?)m.SentAt))
                .ToListAsync();

            return View("~/Views/User/Messages.cshtml", conversations);
        }

        // 📌 البدء في محادثة جديدة من صفحة تفاصيل العقار
        //    يُستدعى من زر "مراسلة صاحب العقار"
        [HttpGet("StartConversation")]
        public async Task<IActionResult> StartConversation(Guid propertyId)
        {
            var currentUserId = _userManager.GetUserId(User);

            var property = await _context.Properties
                .Include(p => p.User)
                .FirstOrDefaultAsync(p => p.PropertyId == propertyId);

            if (property == null)
                return NotFound();

            var ownerId = property.UserId;

            if (ownerId == currentUserId)
            {
                // لا معنى لمحادثة نفسك
                return RedirectToAction("PropertyDetails", new { id = propertyId });
            }

            var conversation = await GetOrCreateConversation(currentUserId, ownerId, propertyId);

            return RedirectToAction("Chat", new { id = conversation.ConversationId });
        }

        // 🎯 دالة خاصة: إيجاد أو إنشاء محادثة بين مستخدمين على عقار معيّن
        private async Task<Conversation> GetOrCreateConversation(string user1Id, string user2Id, Guid propertyId)
        {
            // ترتيب IDs لتفادي ازدواجية (مع اعتبار العقار)
            var a = string.CompareOrdinal(user1Id, user2Id) < 0 ? user1Id : user2Id;
            var b = string.CompareOrdinal(user1Id, user2Id) < 0 ? user2Id : user1Id;

            var existing = await _context.Conversations
                .FirstOrDefaultAsync(c =>
                    c.User1Id == a &&
                    c.User2Id == b &&
                    c.PropertyId == propertyId);

            if (existing != null)
                return existing;

            var conv = new Conversation
            {
                ConversationId = Guid.NewGuid(),
                User1Id = a,
                User2Id = b,
                PropertyId = propertyId,
                CreatedAt = DateTime.Now
            };

            _context.Conversations.Add(conv);
            await _context.SaveChangesAsync();

            return conv;
        }


        // =============================
        // 🗑️ حذف محادثة بالكامل
        // =============================
        [HttpPost("DeleteConversation")]
        public async Task<IActionResult> DeleteConversation(Guid conversationId)
        {
            var userId = _userManager.GetUserId(User);

            var conversation = await _context.Conversations
                .Include(c => c.Messages)
                .FirstOrDefaultAsync(c => c.ConversationId == conversationId);

            if (conversation == null)
                return NotFound();

            // حماية: فقط طرفي المحادثة يمكنهما حذفها
            if (conversation.User1Id != userId && conversation.User2Id != userId)
                return Unauthorized();

            // 🔥 حذف كافة الرسائل أولاً (Cascade يعمل عادة، لكن نتأكد)
            _context.Messages.RemoveRange(conversation.Messages);

            // 🔥 حذف المحادثة نفسها
            _context.Conversations.Remove(conversation);

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "تم حذف المحادثة بنجاح 🗑️";

            return RedirectToAction("Messages");
        }


        // 📄 صفحة الشات لعرض الرسائل الخاصة بمحادثة معيّنة
        [HttpGet("Chat/{id}")]
        public async Task<IActionResult> Chat(Guid id)
        {
            var userId = _userManager.GetUserId(User);

            var conversation = await _context.Conversations
                .Include(c => c.User1)
                .Include(c => c.User2)
                .Include(c => c.Messages)
                    .ThenInclude(m => m.Sender)
                .Include(c => c.Property)
                    .ThenInclude(p => p.PropertyImages)
                .FirstOrDefaultAsync(c => c.ConversationId == id);

            if (conversation == null)
                return NotFound();

            if (conversation.User1Id != userId && conversation.User2Id != userId)
                return Unauthorized();

            // تمرير العقار لصفحة الشات
            ViewBag.Property = conversation.Property;

            return View("~/Views/User/Chat.cshtml", conversation);
        }

        // 📤 إرسال رسالة جديدة داخل المحادثة
        [HttpPost("SendMessage")]
        public async Task<IActionResult> SendMessage(Guid conversationId, string content)
        {
            var userId = _userManager.GetUserId(User);

            if (string.IsNullOrWhiteSpace(content))
                return RedirectToAction("Chat", new { id = conversationId });

            var conversation = await _context.Conversations
                .FirstOrDefaultAsync(c => c.ConversationId == conversationId);

            if (conversation == null)
                return NotFound();

            // حماية: التأكد أن المرسل داخل هذه المحادثة
            if (conversation.User1Id != userId && conversation.User2Id != userId)
                return Unauthorized();

            var receiverId = conversation.User1Id == userId
                ? conversation.User2Id
                : conversation.User1Id;

            var message = new Message
            {
                MessageId = Guid.NewGuid(),
                Content = content,
                ConversationId = conversationId,
                SenderId = userId,
                ReceiverId = receiverId,
                SentAt = DateTime.Now
            };

            _context.Messages.Add(message);
            await _context.SaveChangesAsync();

            return RedirectToAction("Chat", new { id = conversationId });
        }
    }
}
