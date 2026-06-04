using SQLite;
using AgendaApp.Models;

namespace AgendaApp.Services;

public class DatabaseService
{
    private readonly SQLiteAsyncConnection _database;
    private readonly Task _initializeTask;

    public DatabaseService(string dbPath)
    {
        _database = new SQLiteAsyncConnection(dbPath);
        _initializeTask = _database.CreateTableAsync<ContactModel>();
    }

    private Task EnsureInitializedAsync() => _initializeTask;

    public async Task SeedDataAsync()
    {
        await EnsureInitializedAsync();
        var count = await _database.Table<ContactModel>().CountAsync();
        if (count > 0) return;

        var initial = new List<ContactModel>
        {
            new() { Name = "Raúl Saurio", Phone = "3001234567", Email = "raul@maui.com", CreatedAt = DateTime.Now },
            new() { Name = "María Pérez", Phone = "3107654321", Email = "maria@email.com", CreatedAt = DateTime.Now },
            new() { Name = "Carlos Gómez", Phone = "3209876543", Email = "carlos@email.com", CreatedAt = DateTime.Now },
            new() { Name = "Ana Martínez", Phone = "3155555555", Email = "ana@email.com", CreatedAt = DateTime.Now },
        };

        foreach (var c in initial)
            await _database.InsertAsync(c);
    }

    public async Task<List<ContactModel>> GetContactsAsync()
    {
        await EnsureInitializedAsync();
        return await _database.Table<ContactModel>().ToListAsync();
    }

    public async Task<int> SaveContactAsync(ContactModel contact)
    {
        await EnsureInitializedAsync();
        if (contact.Id != 0)
            return await _database.UpdateAsync(contact);
        else
            return await _database.InsertAsync(contact);
    }

    public async Task<int> DeleteContactAsync(ContactModel contact)
    {
        await EnsureInitializedAsync();
        return await _database.DeleteAsync(contact);
    }

    public async Task<List<ContactModel>> SearchContactsAsync(string query)
    {
        await EnsureInitializedAsync();
        return await _database.Table<ContactModel>()
            .Where(c => c.Name.Contains(query) || c.Phone.Contains(query))
            .ToListAsync();
    }
}
