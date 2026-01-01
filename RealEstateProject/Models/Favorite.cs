using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RealEstateProject.Models
{
    public class Favorite
    {
        [Key]
        public int Id { get; set; }  // رقم السجل في الجدول

        [Required]
        public string UserId { get; set; }  // رقم المستخدم الذي أضاف العقار للمفضلة

        [Required]
        public Guid PropertyId { get; set; }  // رقم العقار الذي تمت إضافته للمفضلة

        [ForeignKey("UserId")]
        public virtual ApplicationUser User { get; set; }

        [ForeignKey("PropertyId")]
        public virtual Property Property { get; set; }

        public DateTime AddedAt { get; set; } = DateTime.Now; // وقت الإضافة
        public DateTime AddDate { get; internal set; }
    }
}
