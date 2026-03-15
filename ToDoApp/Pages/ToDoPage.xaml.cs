using System.Collections.ObjectModel;
using System.Linq;
using Microsoft.Maui.Controls;

namespace ToDoApp.Pages
{
    public partial class ToDoPage : ContentPage
    {
        ObservableCollection<ToDoClass> _pendingItems;

        public ToDoPage()
        {
            InitializeComponent();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            RefreshList();
        }

        void RefreshList()
        {
            _pendingItems = new ObservableCollection<ToDoClass>(
                DataService.Instance.ToDoItems
                    .Where(t => t.user_id == DataService.Instance.CurrentUser?.user_id
                             && t.status == "pending"));
            TodoList.ItemsSource = _pendingItems;
        }

        async void OnAddClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new AddToDoPage());
        }

        async void OnItemSelected(object sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.FirstOrDefault() is ToDoClass item)
            {
                ((CollectionView)sender).SelectedItem = null;
                await Navigation.PushAsync(new EditToDoPage(item));
            }
        }

        async void OnDeleteClicked(object sender, EventArgs e)
        {
            if (((Button)sender).CommandParameter is ToDoClass item)
            {
                bool confirmed = await DisplayAlert("Delete", $"Delete \"{item.item_name}\"?", "Yes", "No");
                if (confirmed)
                {
                    DataService.Instance.DeleteItem(item);
                    RefreshList();
                }
            }
        }

        void OnCompleteClicked(object sender, EventArgs e)
        {
            if (((Button)sender).CommandParameter is ToDoClass item)
            {
                DataService.Instance.CompleteItem(item);
                RefreshList();
            }
        }
    }
}
