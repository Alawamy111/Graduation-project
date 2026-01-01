using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace RealEstateProject.Models
{
    public class Conversation
    {
        [Key]
        public Guid ConversationId { get; set; }

        [Required]
        public string User1Id { get; set; }

        [Required]
        public string User2Id { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public Guid? PropertyId { get; set; }
        public virtual Property Property { get; set; }

        public virtual ApplicationUser User1 { get; set; }
        public virtual ApplicationUser User2 { get; set; }

        public virtual ICollection<Message> Messages { get; set; }
    }
}