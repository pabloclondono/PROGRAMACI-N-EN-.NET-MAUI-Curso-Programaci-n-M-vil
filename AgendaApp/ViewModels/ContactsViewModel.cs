using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using AgendaApp.Models;
using AgendaApp.Services;

namespace AgendaApp.ViewModels;

public partial class ContactsViewModel : ObservableObject
{
    private readonly DatabaseService _database;

    [ObservableProperty]
    private ObservableCollection<ContactModel> contacts;

    [ObservableProperty]
    private ContactModel? currentContact;

    [ObservableProperty]
    private string searchText = string.Empty;

    public ContactsViewModel(DatabaseService database)
    {
        _database = database;
        Contacts = new ObservableCollection<ContactModel>();
    }

    [RelayCommand]
    private async Task LoadContactsAsync()
    {
        var contactList = await _database.GetContactsAsync();
        Contacts.Clear();
        foreach (var c in contactList)
            Contacts.Add(c);
    }

    [RelayCommand]
    private async Task SaveContactAsync()
    {
        if (CurrentContact == null) return;
        await _database.SaveContactAsync(CurrentContact);
        await Shell.Current.GoToAsync("..");
    }

    [RelayCommand]
    private async Task DeleteContactAsync(ContactModel? contact)
    {
        if (contact == null) return;
        bool confirm = await Shell.Current.DisplayAlert("Confirmar",
            $"Eliminar a {contact.Name}?", "Sí", "No");
        if (confirm)
        {
            await _database.DeleteContactAsync(contact);
            await LoadContactsAsync();
        }
    }

    [RelayCommand]
    private async Task EditContactAsync(ContactModel? contact)
    {
        if (contact == null) return;
        CurrentContact = contact;
        await Shell.Current.GoToAsync("ContactPage");
    }

    [RelayCommand]
    private async Task SearchAsync()
    {
        if (string.IsNullOrWhiteSpace(SearchText))
            await LoadContactsAsync();
        else
        {
            var results = await _database.SearchContactsAsync(SearchText);
            Contacts.Clear();
            foreach (var c in results)
                Contacts.Add(c);
        }
    }

    [RelayCommand]
    private async Task GoToNewContactAsync()
    {
        CurrentContact = new ContactModel { CreatedAt = DateTime.Now };
        await Shell.Current.GoToAsync("ContactPage");
    }
}
