using AgendaApp.ViewModels;

namespace AgendaApp;

public partial class MainPage : ContentPage
{
    private readonly ContactsViewModel _viewModel;

    public MainPage(ContactsViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = _viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadContactsCommand.ExecuteAsync(null);
    }
}
