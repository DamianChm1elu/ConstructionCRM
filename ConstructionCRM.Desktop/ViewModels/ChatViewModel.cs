using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ConstructionCRM.Models;
using ConstructionCRM.Services;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Linq;

namespace ConstructionCRM.Desktop.ViewModels
{
    public partial class ChatViewModel : ObservableObject
    {
        private readonly ChatService _chatService;
        private readonly AuthService _authService;
        private int _currentUserId; // Mock user ID (admin)

        [ObservableProperty]
        private string searchText = string.Empty;

        // Trigger filter on SearchText change
        partial void OnSearchTextChanged(string value)
        {
            ApplyFilter();
        }

        [ObservableProperty]
        private ObservableCollection<User> availableUsers = new(); // Filtered list

        [ObservableProperty]
        private ObservableCollection<ChatRoom> groupRooms = new();

        [ObservableProperty]
        private ObservableCollection<ChatRoom> privateChats = new();

        [ObservableProperty]
        private ObservableCollection<ChatRoom> allRooms = new(); // Source of truth

        private List<User> _allUsers = new(); // Source of truth





        [ObservableProperty]
        private ObservableCollection<ChatRoom> rooms = new(); // Depreating/Unused binding? Or kept for compatibility?
        // Actually View binds to Rooms? The plan says split. We'll use GroupRooms and PrivateChats.

        private ChatRoom? selectedRoom;
        public ChatRoom? SelectedRoom
        {
            get => selectedRoom;
            set
            {
                if (SetProperty(ref selectedRoom, value))
                {
                    LoadMessages();
                }
            }
        }

        [ObservableProperty]
        private ObservableCollection<ChatMessage> messages = new();

        [ObservableProperty]
        private string newMessageText = string.Empty;

        public ChatViewModel(ChatService chatService, AuthService authService)
        {
            _chatService = chatService;
            _authService = authService;
            
            // Fix Identity: Use real logged in user
            var user = _authService.CurrentUser;
            if (user != null)
            {
                _currentUserId = user.Id;
            }
            else
            {
                // Fallback (should not happen if logged in properly)
                 _currentUserId = 1; 
            }

            // Auto-Refresh: Subscribe to events
            _chatService.MessageReceived += OnMessageReceived;

            LoadData();
        }

        private void OnMessageReceived(object? sender, MessageReceivedEventArgs e)
        {
            // Update on UI Thread
            System.Windows.Application.Current.Dispatcher.Invoke(() =>
            {
                // If message is for current room, add it
                if (SelectedRoom != null && e.RoomId == SelectedRoom.Id)
                {
                    // Check if message already exists to avoid dupes (if we reloaded)
                    if (!Messages.Any(m => m.Id == e.Message.Id))
                    {
                        Messages.Add(e.Message);
                    }
                }
                
                // Refresh room lists to update unread counts or last activity
                // (Optional: Optimization would be to update specific room model instad of full reload)
                // For now, let's just trigger a lightweight update if needed, or leave it.
                // Re-loading rooms might reset selection, so be careful.
                // We will just let the view model's room instances update if they are shared references.
                // Since ChatService holds the master list, and we wrapped them in ObservableCollection, 
                // we might need to refresh if we want "Last Message" preview to update in the list.
                // For this task, main goal is seeing the message in the chat area.
            });
        }

        private void LoadData()
        {
             // Load Users
            _allUsers = _authService.GetAllUsers().Where(u => u.Id != _currentUserId).ToList();
            
            // Load Rooms
            var availableRooms = _chatService.GetAvailableRooms(_currentUserId);
            AllRooms = new ObservableCollection<ChatRoom>(availableRooms);

            ApplyFilter();
            
            if (SelectedRoom == null)
                SelectedRoom = AllRooms.FirstOrDefault();
            
            if (SelectedRoom != null)
                LoadMessages();
        }

        private void ApplyFilter()
        {
            var lower = SearchText.ToLower();

            // 1. Filter Users
            var filteredUsers = _allUsers.Where(u => 
                string.IsNullOrEmpty(SearchText) ||
                (u.Username.ToLower().Contains(lower) || 
                 u.FirstName.ToLower().Contains(lower) || 
                 u.LastName.ToLower().Contains(lower))
            ).ToList();
            AvailableUsers = new ObservableCollection<User>(filteredUsers);

            // 2. Filter Rooms
            var filteredRooms = AllRooms.Where(r => 
                string.IsNullOrEmpty(SearchText) ||
                r.Name.ToLower().Contains(lower)
            ).ToList();

            // 3. Split
            GroupRooms = new ObservableCollection<ChatRoom>(
                filteredRooms.Where(r => r.Type != ChatRoomType.Private)
            );
            
            PrivateChats = new ObservableCollection<ChatRoom>(
                filteredRooms.Where(r => r.Type == ChatRoomType.Private)
            );
        }

        private void LoadUsers() => LoadData();
        private void LoadRooms() => LoadData();

        private void LoadMessages()
        {
            if (SelectedRoom == null) return;
            var msgs = _chatService.GetRoomMessages(SelectedRoom.Id);
            Messages = new ObservableCollection<ChatMessage>(msgs);
        }

        [RelayCommand]
        private void SendMessage()
        {
            if (string.IsNullOrWhiteSpace(NewMessageText) || SelectedRoom == null) return;

            _chatService.SendMessage(SelectedRoom.Id, _currentUserId, NewMessageText);
            NewMessageText = "";
            // LoadMessages(); // No longer needed, event handler will add it!
        }

        [RelayCommand]
        private void RefreshChat()
        {
            LoadData(); // Reload everything
        }

        [RelayCommand]
        private void StartPrivateChat(User? otherUser)
        {
            if (otherUser == null) return;

            // 1. Try to find existing private room in ALL rooms (not just filtered/visible ones)
            // We need to look at _chatService's logic/naming convention or check member IDs if exposed.
            // Since we only have 'AllRooms' which are the ones the user belongs to...
            // If the room exists, the user MUST be a member, so it MUST be in AllRooms.
            
            var existingRoom = AllRooms.FirstOrDefault(r => 
                r.Type == ChatRoomType.Private && 
                r.Name.Contains(otherUser.Username)); // Basic name check
            
            if (existingRoom != null)
            {
                SelectedRoom = existingRoom;
                // Ensure it's in the filtered view if filter is active
                SearchText = ""; // Clear filter to show it
                return;
            }
            
            // 2. Create new
            var newRoom = _chatService.CreatePrivateRoom(_currentUserId, otherUser.Id);
            
            // 3. Add to local list immediately so we don't need full reload that might reset UI state
            if (newRoom != null)
            {
                AllRooms.Add(newRoom);
                ApplyFilter(); // Refresh lists
                SelectedRoom = newRoom;
            }
        }
    }
}
