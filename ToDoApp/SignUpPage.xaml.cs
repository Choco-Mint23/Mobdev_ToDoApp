using Microsoft.Maui.Controls;

namespace ToDoApp
{
    public partial class SignUpPage : ContentPage
    {
        public SignUpPage()
        {
            InitializeComponent();
        }

        async void OnSignUpClicked(object sender, EventArgs e)
        {
            string username = UsernameEntry.Text?.Trim() ?? "";
            string email    = EmailEntry.Text?.Trim() ?? "";
            string password = PasswordEntry.Text ?? "";
            string confirm  = ConfirmPasswordEntry.Text ?? "";

            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
            {
                await DisplayAlert("Error", "Please fill in all fields.", "OK");
                return;
            }

            if (password != confirm)
            {
                await DisplayAlert("Error", "Passwords do not match.", "OK");
                return;
            }

            bool registered = DataService.Instance.RegisterUser(username, email, password);
            if (!registered)
            {
                await DisplayAlert("Error", "An account with that email already exists.", "OK");
                return;
            }

            await DisplayAlert("Success", "Account created! Please sign in.", "OK");
            await Navigation.PopAsync();
        }

        async void OnSignInClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}
