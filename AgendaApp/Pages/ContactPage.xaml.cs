using AgendaApp.ViewModels;

namespace AgendaApp.Pages;

public partial class ContactPage : ContentPage
{
    private readonly ContactsViewModel _viewModel;

    public ContactPage(ContactsViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = _viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        bool isNew = _viewModel.CurrentContact?.Id == 0;
        Title = isNew ? "Nuevo Contacto" : "Editar Contacto";
        tituloLabel.Text = isNew ? "Nuevo Contacto" : "Editar Contacto";
    }
}
