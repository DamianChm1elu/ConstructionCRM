using System;
using System.Collections.Generic;
using System.Linq;
using ConstructionCRM.Models;

namespace ConstructionCRM.Services
{
    public class ChatService
    {
        private List<ChatRoom> _chatRooms = new List<ChatRoom>();
        private List<ChatMessage> _messages = new List<ChatMessage>();
        private List<ChatUserStatus> _userStatuses = new List<ChatUserStatus>();
        private int _nextMessageId = 1;
        private int _nextRoomId = 1;
        private AuthService _authService;

        public event EventHandler<MessageReceivedEventArgs> MessageReceived;
        public event EventHandler<UserStatusChangedEventArgs> UserStatusChanged;

        public ChatService()
        {
            _authService = new AuthService();
            InitializeDefaultRooms();
            InitializeUserStatuses();
        }

        private void InitializeDefaultRooms()
        {
            // Czat całej firmy
            _chatRooms.Add(new ChatRoom
            {
                Id = _nextRoomId++,
                Name = "💬 Firma - Ogólny",
                Description = "Czat ogólny dla całej firmy",
                Type = ChatRoomType.CompanyWide,
                CreatedDate = DateTime.Now,
                CreatedBy = 1,
                IsActive = true,
                RoomCode = "COMPANY",
                LastActivity = DateTime.Now
            });

            // Ekipa montażowa A
            _chatRooms.Add(new ChatRoom
            {
                Id = _nextRoomId++,
                Name = "🔧 Ekipa Montażowa A",
                Description = "Czat ekipy montażowej A",
                Type = ChatRoomType.Team,
                CreatedDate = DateTime.Now,
                CreatedBy = 1,
                IsActive = true,
                RoomCode = "TEAM_A",
                LastActivity = DateTime.Now
            });

            // Ekipa montażowa B
            _chatRooms.Add(new ChatRoom
            {
                Id = _nextRoomId++,
                Name = "🔧 Ekipa Montażowa B",
                Description = "Czat ekipy montażowej B",
                Type = ChatRoomType.Team,
                CreatedDate = DateTime.Now,
                CreatedBy = 1,
                IsActive = true,
                RoomCode = "TEAM_B",
                LastActivity = DateTime.Now
            });

            // Magazyn
            _chatRooms.Add(new ChatRoom
            {
                Id = _nextRoomId++,
                Name = "📦 Dział Magazynowy",
                Description = "Czat pracowników magazynu",
                Type = ChatRoomType.Department,
                CreatedDate = DateTime.Now,
                CreatedBy = 1,
                IsActive = true,
                RoomCode = "WAREHOUSE",
                LastActivity = DateTime.Now
            });

            // Ogłoszenia
            _chatRooms.Add(new ChatRoom
            {
                Id = _nextRoomId++,
                Name = "📢 Ogłoszenia",
                Description = "Ogłoszenia firmy (tylko odczyt)",
                Type = ChatRoomType.Announcements,
                CreatedDate = DateTime.Now,
                CreatedBy = 1,
                IsActive = true,
                RoomCode = "ANNOUNCEMENTS",
                LastActivity = DateTime.Now
            });

            // Przykładowe wiadomości
            AddMessage(new ChatMessage
            {
                ChatRoomId = 1,
                SenderId = 1,
                SenderName = "Admin",
                Content = "👋 Witamy w firmowym czacie!",
                SentDate = DateTime.Now.AddMinutes(-60),
                Type = MessageType.System
            });

            AddMessage(new ChatMessage
            {
                ChatRoomId = 1,
                SenderId = 2,
                SenderName = "Manager",
                Content = "Proszę o aktualizację harmonogramu na jutro",
                SentDate = DateTime.Now.AddMinutes(-30),
                Type = MessageType.Text
            });

            AddMessage(new ChatMessage
            {
                ChatRoomId = 5,
                SenderId = 1,
                SenderName = "Admin",
                Content = "📅 Spotkanie firmowe w piątek o 10:00",
                SentDate = DateTime.Now.AddHours(-2),
                Type = MessageType.Notification
            });
        }

        private void InitializeUserStatuses()
        {
            var users = _authService.GetAllUsers();
            foreach (var user in users.Where(u => u.IsActive))
            {
                _userStatuses.Add(new ChatUserStatus
                {
                    UserId = user.Id,
                    Username = user.Username,
                    IsOnline = false,
                    LastSeen = DateTime.Now.AddHours(-1),
                    Status = "Offline",
                    CurrentRoom = ""
                });
            }
        }

        public List<ChatRoom> GetAvailableRooms(int userId)
{
    var user = _authService.GetAllUsers().FirstOrDefault(u => u.Id == userId);
    if (user == null) return new List<ChatRoom>();

    var availableRooms = new List<ChatRoom>();

    foreach (var room in _chatRooms.Where(r => r.IsActive))
    {
        // Ogólne pokoje dostępne dla wszystkich
        if (room.Type == ChatRoomType.CompanyWide || 
            room.Type == ChatRoomType.Announcements)
        {
            availableRooms.Add(room);
        }
        // Pokój magazynowy tylko dla magazynierów
        else if (room.Type == ChatRoomType.Department && 
                 room.Name.Contains("Magazynowy") && 
                 user.Role == "Warehouse")
        {
            availableRooms.Add(room);
        }
        // Pokój montażystów
        else if (room.Type == ChatRoomType.Team && 
                 user.Role == "Installer")
        {
            // Sprawdź do której ekipy należy użytkownik (prosta logika)
            if (user.Username == "montazysta") // Dla przykładu
                availableRooms.Add(room);
        }
        // Pokój dla managerów
        else if (room.Type == ChatRoomType.Department && 
                 room.Name.Contains("Biuro") && 
                 (user.Role == "Manager" || user.Role == "Admin"))
        {
            availableRooms.Add(room);
        }
        // Pokój prywatny (jeśli użytkownik jest członkiem)
        else if (room.Type == ChatRoomType.Private && 
                 room.MemberIds.Contains(userId))
        {
            availableRooms.Add(room);
        }
        // Pokój projektowy (jeśli użytkownik jest członkiem)
        else if (room.Type == ChatRoomType.Project && 
                 room.MemberIds.Contains(userId))
        {
            availableRooms.Add(room);
        }
    }

    return availableRooms;
}

        public List<ChatMessage> GetRoomMessages(int roomId, int lastMessageId = 0)
        {
            var messages = _messages
                .Where(m => m.ChatRoomId == roomId && m.Id > lastMessageId)
                .OrderBy(m => m.SentDate)
                .ToList();

            // Oznacz jako przeczytane
            foreach (var msg in messages.Where(m => !m.IsRead))
            {
                msg.IsRead = true;
            }

            return messages;
        }

        public ChatMessage AddMessage(ChatMessage message)
        {
            message.Id = _nextMessageId++;
            message.SentDate = DateTime.Now;
            message.IsRead = false;

            _messages.Add(message);

            // Aktualizuj ostatnią aktywność pokoju
            var room = _chatRooms.FirstOrDefault(r => r.Id == message.ChatRoomId);
            if (room != null)
            {
                room.LastActivity = DateTime.Now;
                room.UnreadCount++;
            }

            // Wywołaj event
            MessageReceived?.Invoke(this, new MessageReceivedEventArgs
            {
                Message = message,
                RoomId = message.ChatRoomId
            });

            return message;
        }

        public ChatMessage SendMessage(int roomId, int senderId, string content, MessageType type = MessageType.Text)
        {
            var sender = _authService.GetAllUsers().FirstOrDefault(u => u.Id == senderId);
            if (sender == null) return null;

            var message = new ChatMessage
            {
                ChatRoomId = roomId,
                SenderId = senderId,
                SenderName = sender.Username,
                Content = content,
                Type = type
            };

            return AddMessage(message);
        }

        public ChatRoom CreatePrivateRoom(int user1Id, int user2Id, string roomName = "")
        {
            var user1 = _authService.GetAllUsers().FirstOrDefault(u => u.Id == user1Id);
            var user2 = _authService.GetAllUsers().FirstOrDefault(u => u.Id == user2Id);

            if (user1 == null || user2 == null) return null;

            var room = new ChatRoom
            {
                Id = _nextRoomId++,
                Name = string.IsNullOrEmpty(roomName) ?
                    $"💬 {user1.Username} ↔ {user2.Username}" : roomName,
                Description = "Prywatna rozmowa",
                Type = ChatRoomType.Private,
                MemberIds = new List<int> { user1Id, user2Id },
                CreatedDate = DateTime.Now,
                CreatedBy = user1Id,
                IsActive = true,
                RoomCode = $"PRIVATE_{user1Id}_{user2Id}",
                LastActivity = DateTime.Now
            };

            _chatRooms.Add(room);
            return room;
        }

        public ChatRoom CreateTeamRoom(string name, string description, int creatorId, List<int> memberIds)
        {
            var room = new ChatRoom
            {
                Id = _nextRoomId++,
                Name = name,
                Description = description,
                Type = ChatRoomType.Team,
                MemberIds = memberIds,
                CreatedDate = DateTime.Now,
                CreatedBy = creatorId,
                IsActive = true,
                RoomCode = $"TEAM_{DateTime.Now.Ticks}",
                LastActivity = DateTime.Now
            };

            _chatRooms.Add(room);
            return room;
        }

        public void UpdateUserStatus(int userId, bool isOnline, string status = "", string currentRoom = "")
        {
            var userStatus = _userStatuses.FirstOrDefault(u => u.UserId == userId);
            if (userStatus == null) return;

            bool statusChanged = userStatus.IsOnline != isOnline || userStatus.Status != status;

            userStatus.IsOnline = isOnline;
            userStatus.LastSeen = DateTime.Now;
            userStatus.Status = string.IsNullOrEmpty(status) ? (isOnline ? "Available" : "Offline") : status;
            userStatus.CurrentRoom = currentRoom;

            if (statusChanged)
            {
                UserStatusChanged?.Invoke(this, new UserStatusChangedEventArgs
                {
                    UserId = userId,
                    Username = userStatus.Username,
                    IsOnline = isOnline,
                    Status = userStatus.Status
                });
            }
        }

        public List<ChatUserStatus> GetOnlineUsers()
        {
            return _userStatuses.Where(u => u.IsOnline).ToList();
        }

        public List<ChatUserStatus> GetAllUserStatuses()
        {
            return _userStatuses;
        }

        public int GetUnreadCount(int userId)
        {
            var userRooms = GetAvailableRooms(userId);
            return userRooms.Sum(r => r.UnreadCount);
        }

        public void MarkRoomAsRead(int roomId, int userId)
        {
            var room = _chatRooms.FirstOrDefault(r => r.Id == roomId);
            if (room != null)
            {
                room.UnreadCount = 0;
            }
        }
    }

    public class MessageReceivedEventArgs : EventArgs
    {
        public ChatMessage Message { get; set; }
        public int RoomId { get; set; }
    }

    public class UserStatusChangedEventArgs : EventArgs
    {
        public int UserId { get; set; }
        public string Username { get; set; }
        public bool IsOnline { get; set; }
        public string Status { get; set; }
    }
}