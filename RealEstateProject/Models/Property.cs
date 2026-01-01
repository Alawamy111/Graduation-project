using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RealEstateProject.Models
{
    public class Property
    {
        [Key]
        public Guid PropertyId { get; set; }  // المفتاح الأساسي للعقار

        // معرف المستخدم الذي أضاف العقار
        public string UserId { get; set; }

        // بريد المالك - اختياري
        public string? OwnerEmail { get; set; }

        // علاقة المستخدم صاحب العقار
        public virtual ApplicationUser User { get; set; }

        // عنوان العقار (مثال: منزل للبيع في البركة)
        [Required, StringLength(150)]
        public string Title { get; set; }

        // وصف تفصيلي للعقار
        [StringLength(1000)]
        public string Description { get; set; }

        // سعر العقار
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        // مساحة العقار بالمتر (مهمة لجميع أنواع العقارات)
        public float Area { get; set; }

        // المدينة (مثال: بنغازي)
        [StringLength(100)]
        public string City { get; set; }

        // العنوان التفصيلي (مثال: الليثي - شارع العروبة)
        [StringLength(255)]
        public string Address { get; set; }

        // المنطقة أو الحي (ميزة جديدة للبحث المتقدم)
        [StringLength(150)]
        public string? Region { get; set; }   // يمكن تركها فارغة

        // ***************** خصائص البحث المتقدم الجديدة *****************

        // نوع العقار (منزل - شقة - فيلا - شاليه - أرض)
        [StringLength(50)]
        public string PropertyType { get; set; }

        // عدد الغرف (يظهر فقط للعقارات السكنية)
        public int? Bedrooms { get; set; }   // اختياري ليتناسب مع الأرض

        // عدد الحمامات (يظهر فقط للعقارات السكنية)
        public int? Bathrooms { get; set; }  // اختياري

        // هل يوجد موقف سيارات؟
        public bool HasParking { get; set; } = false;

        // *******************************************************************

        // صور العقار
        public virtual ICollection<PropertyImage> Images { get; set; }

        // حالة الموافقة من الإدارة
        public bool IsApproved { get; set; } = false;

        // تاريخ الإضافة
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // إحداثيات الموقع
        public float? Latitude { get; set; }
        public float? Longitude { get; set; }

        // علاقات أخرى
        public virtual ICollection<PropertyImage> PropertyImages { get; set; }
        public virtual ICollection<Favorite> Favorites { get; set; }
    }
}