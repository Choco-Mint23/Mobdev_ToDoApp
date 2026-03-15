namespace ToDoApp;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
       
        return new Window(new NavigationPage(new SignInPage())
        {
            BarBackgroundColor = Color.FromArgb("#7C6FCD"),
            BarTextColor = Colors.White
        });
    }
}