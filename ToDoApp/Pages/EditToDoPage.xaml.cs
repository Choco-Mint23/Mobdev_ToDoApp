using Microsoft.Maui.Controls;

namespace ToDoApp.Pages
{
    public partial class EditToDoPage : ContentPage
    {
        private readonly ToDoClass _item;

        public EditToDoPage(ToDoClass item)
        {
            InitializeComponent();
            _item = item;

            TitleEntry.Text   = item.item_name;
            DetailsEditor.Text = item.item_description;
        }

        async void OnUpdateClicked(object sender, EventArgs e)
        {
            string newTitle   = TitleEntry.Text?.Trim() ?? "";
            string newDetails = DetailsEditor.Text?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(newTitle))
            {
                await DisplayAlert("Error", "Title cannot be empty.", "OK");
                return;
            }

            _item.item_name        = newTitle;
            _item.item_description = newDetails;
            await DisplayAlert("Updated", "Task updated successfully.", "OK");
            await Navigation.PopAsync();
        }

        async void OnCompleteClicked(object sender, EventArgs e)
        {
            DataService.Instance.CompleteItem(_item);
            await Navigation.PopAsync();
        }

        async void OnDeleteClicked(object sender, EventArgs e)
        {
            bool confirmed = await DisplayAlert("Delete", $"Delete \"{_item.item_name}\"?", "Yes", "No");
            if (confirmed)
            {
                DataService.Instance.DeleteItem(_item);
                await Navigation.PopAsync();
            }
        }
    }
}
