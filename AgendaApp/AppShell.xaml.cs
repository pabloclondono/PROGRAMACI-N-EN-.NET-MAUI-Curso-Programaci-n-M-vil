using AgendaApp.Pages;

namespace AgendaApp;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute("ContactPage", typeof(ContactPage));
    }
}
