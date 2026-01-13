using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ConstructionCRM.Models
{
    public enum ChatRoomType
    {
        CompanyWide,
        Team,
        Department,
        Private,
        Project,
        Announcements
    }

    public class ChatRoom
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public ChatRoomType Type { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public int CreatedBy { get; set; } // UserId
        
        // Extended properties for ChatService
        [NotMapped]
        public string DuplicateName => Name; 
        
        public string RoomCode { get; set; } = string.Empty;
        public DateTime LastActivity { get; set; } = DateTime.Now;
        public int UnreadCount { get; set; }

        public virtual ICollection<ChatMessage> Messages { get; set; } = new List<ChatMessage>();
        public virtual ICollection<ChatParticipant> Participants { get; set; } = new List<ChatParticipant>();
        
        [NotMapped]
        public List<int> MemberIds { get; set; } = new List<int>(); // For in-memory service simulation or backward compatibility
    }

    public class ChatMessage
    {
        [Key]
        public int Id { get; set; }
        public int ChatRoomId { get; set; }
        [ForeignKey("ChatRoomId")]
        public virtual ChatRoom? ChatRoom { get; set; }
        
        public int SenderId { get; set; } // User Id
        public string SenderName { get; set; } = string.Empty; // Cache name
        
        public string Content { get; set; } = string.Empty;
        public DateTime SentDate { get; set; } = DateTime.Now;
        public bool IsRead { get; set; } = false;
        
        public MessageType Type { get; set; } = MessageType.Text;
        public string AttachmentUrl { get; set; } = string.Empty;
    }

    public class ChatParticipant
    {
        [Key]
        public int Id { get; set; }
        public int ChatRoomId { get; set; }
        public int UserId { get; set; }
        public DateTime JoinedDate { get; set; } = DateTime.Now;
        public DateTime? LastReadDate { get; set; }
    }

    public class Notification
    {
        [Key]
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public bool IsRead { get; set; } = false;
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public string ActionUrl { get; set; } = string.Empty;
    }

    public enum MessageType
    {
        Text,
        Image,
        File,
        System,
        Notification
    }

    public class ChatUserStatus
    {
        public int UserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public bool IsOnline { get; set; }
        public DateTime LastSeen { get; set; }
        public string Status { get; set; } = "Offline";
        public string CurrentRoom { get; set; } = string.Empty;
    }
}