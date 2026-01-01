using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RealEstateProject.Models
{
    /// <summary>
    /// يمثل هذا الكلاس صورة مرتبطة بعقار معيّن في النظام.
    /// </summary>
    public class PropertyImage
    {
        [Key]
        public int Id { get; set; }  // المفتاح الأساسي (Auto Increment)

        [Required]
        [StringLength(500)]
        public string ImageUrl { get; set; }  // رابط الصورة أو اسم الملف داخل wwwroot

        public bool IsMain { get; set; } = false; // تحدد إن كانت الصورة رئيسية


        [Required]
        public Guid PropertyId { get; set; }  // المفتاح الأجنبي الذي يشير إلى العقار

        [ForeignKey("PropertyId")]
        public virtual Property Property { get; set; }  // العلاقة العكسية مع جدول العقارات
    }
}
