using System.Collections.ObjectModel;
using System.Linq;
using Microsoft.Maui.Controls;

namespace ToDoApp.Pages
{
    public partial class CompletedPage : ContentPage
    {
        public CompletedPage()
        {
            InitializeComponent();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            CompletedList.ItemsSource = new ObservableCollection<ToDoClass>(
                DataService.Instance.ToDoItems
                    .Where(t => t.user_id == DataService.Instance.CurrentUser?.user_id
                             && t.status == "completed"));
        }
    }
}
