using Microsoft.Maui.Controls;

namespace ToDoApp.Pages
{
    public partial class AddToDoPage : ContentPage
    {
        public AddToDoPage()
        {
            InitializeComponent();
        }

        async void OnAddClicked(object sender, EventArgs e)
        {
            string title   = TitleEntry.Text?.Trim() ?? "";
            string details = DetailsEditor.Text?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(title))
            {
                await DisplayAlert("Error", "Please enter a title.", "OK");
                return;
            }

            DataService.Instance.AddItem(title, details);
            await Navigation.PopAsync();
        }
    }
}
