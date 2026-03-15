using ToDoApp.Pages;

namespace ToDoApp;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        // Register push navigation routes
        Routing.RegisterRoute(nameof(AddToDoPage), typeof(AddToDoPage));
        Routing.RegisterRoute(nameof(EditToDoPage), typeof(EditToDoPage));
    }
}
