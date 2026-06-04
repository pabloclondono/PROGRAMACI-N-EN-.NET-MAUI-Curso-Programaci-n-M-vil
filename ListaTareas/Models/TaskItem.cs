using CommunityToolkit.Mvvm.ComponentModel;

namespace ListaTareas.Models;

public partial class TaskItem : ObservableObject
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    private bool isCompleted;
    public bool IsCompleted
    {
        get => isCompleted;
        set => SetProperty(ref isCompleted, value);
    }

    public DateTime CreatedAt { get; set; }
}
