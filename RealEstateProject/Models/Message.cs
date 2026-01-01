using System;
using System.ComponentModel.DataAnnotations;

namespace RealEstateProject.Models
{
    public class Message
    {
        [Key]
        public Guid MessageId { get; set; } = Guid.NewGuid();

        [Required]
        public string Content { get; set; }

        public string Subject { get; set; }

        public DateTime SentAt { get; set; } = DateTime.Now;

        public Guid ConversationId { get; set; }
        public virtual Conversation Conversation { get; set; }

        public string SenderId { get; set; }
        public virtual ApplicationUser Sender { get; set; }

        public string ReceiverId { get; set; }
        public virtual ApplicationUser Receiver { get; set; }
    }
}