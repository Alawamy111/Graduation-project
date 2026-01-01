using Microsoft.AspNetCore.Identity;
using System.Collections.Generic;

namespace RealEstateProject.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; }  // الاسم الكامل للمستخدم

        // 🔗 العلاقات
        public virtual ICollection<Property> Properties { get; set; }  // العقارات التي أضافها
        public virtual ICollection<Favorite> Favorites { get; set; }  // العقارات المفضلة لديه
        public virtual ICollection<Message> SentMessages { get; set; }  // الرسائل المرسلة
        public virtual ICollection<Message> ReceivedMessages { get; set; }  // الرسائل المستقبلة
    }
}
