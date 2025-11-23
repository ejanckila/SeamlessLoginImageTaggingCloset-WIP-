using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Storage;
using SeamlessClosetReal.Models;

namespace SeamlessClosetReal.TaggingSystem;

public class MainViewModel : INotifyPropertyChanged
{
    private string? _selectedImagePath;

    public ObservableCollection<ClothingItem> Clothes { get; } = new();

    public ObservableCollection<TagOption> AvailableTags { get; } = new()
    {
        new TagOption("Casual"), new TagOption("Formal"), new TagOption("Semi-Formal"), new TagOption("Athletic"),
        new TagOption("Hot"), new TagOption("Warm"), new TagOption("Cool"), new TagOption("Freezing"),
        new TagOption("Long Sleeve"), new TagOption("Short Sleeve"), new TagOption("Sleeveless"),
        new TagOption("Vest"), new TagOption("Hoodie"), new TagOption("Jacket"),
        new TagOption("Shorts"), new TagOption("Skirt"), new TagOption("Mid-Length Pants"), new TagOption("Long Pants"), new TagOption("Leggings"),
        new TagOption("Shoes"), new TagOption("Socks"), new TagOption("Hats"), new TagOption("Jewelry"),
        new TagOption("Jewel tone"), new TagOption("Pastel tone"), new TagOption("Earth tone"), new TagOption("Neutral tone"), new TagOption("Flourescent tone"), new TagOption("Shade tone")
    };

    public string? SelectedImagePath
    {
        get => _selectedImagePath;
        set
        {
            if (_selectedImagePath == value) return;
            _selectedImagePath = value;
            OnPropertyChanged(nameof(SelectedImagePath));
            ((Command)SaveItemCommand).ChangeCanExecute();
        }
    }

    public ICommand PickImageCommand { get; }
    public ICommand SaveItemCommand { get; }

    public MainViewModel()
    {
        foreach (var t in AvailableTags)
        {
            t.PropertyChanged += (_, e) =>
            {
                if (e.PropertyName == nameof(TagOption.IsSelected))
                    OnPropertyChanged(nameof(PendingTagsDisplay));
            };
        }

        PickImageCommand = new Command(async () => await PickImageAsync());
        SaveItemCommand = new Command(SaveItem, () => !string.IsNullOrWhiteSpace(SelectedImagePath));
    }

    public string PendingTagsDisplay => string.Join(", ", AvailableTags.Where(t => t.IsSelected).Select(t => t.Name));

    private async Task PickImageAsync()
    {
        var result = await FilePicker.Default.PickAsync(new PickOptions { PickerTitle = "Select clothing image", FileTypes = FilePickerFileType.Images });
        if (result != null)
        {
            SelectedImagePath = result.FullPath;
            ResetTagSelections();
        }
    }

    private void ResetTagSelections()
    {
        foreach (var t in AvailableTags)
            t.IsSelected = false;
    }

    private void SaveItem()
    {
        if (string.IsNullOrWhiteSpace(SelectedImagePath)) return;

        var selectedTags = AvailableTags.Where(t => t.IsSelected).Select(t => t.Name).ToList();
        if (!selectedTags.Any()) return;

        Clothes.Add(new ClothingItem
        {
            ImagePath = SelectedImagePath!,
            Tags = selectedTags
        });

        SelectedImagePath = null;
        ResetTagSelections();
        ((Command)SaveItemCommand).ChangeCanExecute();
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}

public class TagOption : INotifyPropertyChanged
{
    private bool _isSelected;
    public string Name { get; }
    public bool IsSelected
    {
        get => _isSelected;
        set
        {
            if (_isSelected == value) return;
            _isSelected = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsSelected)));
        }
    }
    public TagOption(string name) => Name = name;
    public event PropertyChangedEventHandler? PropertyChanged;
}
