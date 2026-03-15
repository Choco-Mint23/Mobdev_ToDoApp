using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace ToDoApp
{
    
    public class DataService
    {
        // ── Singleton ──────────────────────────────────────────────────────────
        private static DataService _instance;
        public static DataService Instance => _instance ??= new DataService();

        // ── State ──────────────────────────────────────────────────────────────
        public List<UserClass> Users { get; } = new List<UserClass>();
        public ObservableCollection<ToDoClass> ToDoItems { get; } = new ObservableCollection<ToDoClass>();

        public UserClass CurrentUser { get; set; }

        private int _nextUserId = 1;
        private int _nextItemId = 1;

        // ── User helpers ───────────────────────────────────────────────────────
        public bool RegisterUser(string username, string email, string password)
        {
            if (Users.Any(u => u.email == email))
                return false;   // email already taken

            Users.Add(new UserClass
            {
                user_id  = _nextUserId++,
                username = username,
                email    = email,
                password = password
            });
            return true;
        }

        public UserClass Login(string email, string password)
        {
            return Users.FirstOrDefault(u => u.email == email && u.password == password);
        }

        // ── ToDo helpers ───────────────────────────────────────────────────────
        public void AddItem(string name, string description)
        {
            ToDoItems.Add(new ToDoClass
            {
                item_id          = _nextItemId++,
                item_name        = name,
                item_description = description,
                status           = "pending",
                user_id          = CurrentUser?.user_id ?? 0
            });
        }

        public void DeleteItem(ToDoClass item)
        {
            ToDoItems.Remove(item);
        }

        public void CompleteItem(ToDoClass item)
        {
            item.status = "completed";
        }

        
        public IEnumerable<ToDoClass> GetItemsByStatus(string status)
        {
            return ToDoItems.Where(t => t.user_id == CurrentUser?.user_id && t.status == status);
        }
    }
}
