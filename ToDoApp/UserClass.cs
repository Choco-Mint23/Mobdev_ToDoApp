using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace ToDoApp
{
    public class UserClass : INotifyPropertyChanged
    {
        int _user_id;
        string _username;
        string _email;
        string _password;

        public int user_id
        {
            get => _user_id;
            set { _user_id = value; OnPropertyChanged(); }
        }

        public string username
        {
            get => _username;
            set { _username = value; OnPropertyChanged(); }
        }

        public string email
        {
            get => _email;
            set { _email = value; OnPropertyChanged(); }
        }

        public string password
        {
            get => _password;
            set { _password = value; OnPropertyChanged(); }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = "")
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
