using Microsoft.EntityFrameworkCore;
using PracticeWork8.Data;
using PracticeWork8.Models;
using PracticeWork8.MVVM;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Windows.Input;

namespace PracticeWork8.ViewModels;

public class MainViewModel : BindableBase
{
    private readonly AppDbContext _dbContext;

    public ObservableCollection<RealEstateObject> RealEstateObjects { get; set; } = new();

    public ObservableCollection<StatusOption> StatusOptions { get; set; } = new()
    {
        new StatusOption { Name = "Вільний", Status = RentalStatus.Available },
        new StatusOption { Name = "В оренді", Status = RentalStatus.Rented },
        new StatusOption { Name = "Заброньований", Status = RentalStatus.Reserved },
        new StatusOption { Name = "Обслуговування", Status = RentalStatus.Maintenance }
    };

    public ObservableCollection<string> SortOptions { get; set; } = new()
    {
        "За назвою",
        "За ціною ↑",
        "За ціною ↓",
        "За статусом"
    };

    private string _newTitle = string.Empty;
    public string NewTitle
    {
        get => _newTitle;
        set => SetProperty(ref _newTitle, value);
    }

    private string _newAddress = string.Empty;
    public string NewAddress
    {
        get => _newAddress;
        set => SetProperty(ref _newAddress, value);
    }

    private string _newAreaText = string.Empty;
    public string NewAreaText
    {
        get => _newAreaText;
        set => SetProperty(ref _newAreaText, value);
    }

    private string _newPriceText = string.Empty;
    public string NewPriceText
    {
        get => _newPriceText;
        set => SetProperty(ref _newPriceText, value);
    }

    private string _newOwnerName = string.Empty;
    public string NewOwnerName
    {
        get => _newOwnerName;
        set => SetProperty(ref _newOwnerName, value);
    }

    private string _newOwnerPhone = string.Empty;
    public string NewOwnerPhone
    {
        get => _newOwnerPhone;
        set => SetProperty(ref _newOwnerPhone, value);
    }

    private StatusOption _selectedStatusOption;
    public StatusOption SelectedStatusOption
    {
        get => _selectedStatusOption;
        set => SetProperty(ref _selectedStatusOption, value);
    }

    private string _selectedSortOption = "За назвою";
    public string SelectedSortOption
    {
        get => _selectedSortOption;
        set => SetProperty(ref _selectedSortOption, value);
    }

    private int _totalCount;
    public int TotalCount
    {
        get => _totalCount;
        set => SetProperty(ref _totalCount, value);
    }

    public ICommand SaveCommand { get; }

    public ICommand ClearCommand { get; }

    public ICommand SortCommand { get; }

    public MainViewModel()
    {
        _dbContext = new AppDbContext();
        _dbContext.Database.EnsureCreated();

        _selectedStatusOption = StatusOptions.First();

        SaveCommand = new RelayCommand(SaveNewRealEstateObject);
        ClearCommand = new RelayCommand(ClearForm);
        SortCommand = new RelayCommand(ReloadObjects);

        ReloadObjects();
    }

    private void ReloadObjects()
    {
        var query = _dbContext.RealEstateObjects
            .Include(x => x.Owner)
            .AsNoTracking();

        var items = SelectedSortOption switch
        {
            "За ціною ↑" => query.OrderBy(x => x.Price).ToList(),
            "За ціною ↓" => query.OrderByDescending(x => x.Price).ToList(),
            "За статусом" => query.OrderBy(x => x.RentalStatus).ToList(),
            _ => query.OrderBy(x => x.Title).ToList()
        };

        RealEstateObjects.Clear();

        foreach (var item in items)
        {
            RealEstateObjects.Add(item);
        }

        TotalCount = RealEstateObjects.Count;
    }

    private void SaveNewRealEstateObject()
    {
        if (string.IsNullOrWhiteSpace(NewTitle))
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(NewAddress))
        {
            return;
        }

        if (!TryParseNumber(NewAreaText, out double area))
        {
            return;
        }

        if (!TryParseNumber(NewPriceText, out double price))
        {
            return;
        }

        Owner owner = _dbContext.Owners
            .FirstOrDefault(x => x.FullName == NewOwnerName)
            ?? new Owner
            {
                FullName = NewOwnerName,
                Phone = NewOwnerPhone
            };

        if (owner.OwnerId == 0)
        {
            _dbContext.Owners.Add(owner);
        }

        RealEstateObject realEstateObject = new()
        {
            Title = NewTitle,
            Address = NewAddress,
            Area = area,
            Price = price,
            RentalStatus = SelectedStatusOption.Status,
            Owner = owner
        };

        _dbContext.RealEstateObjects.Add(realEstateObject);
        _dbContext.SaveChanges();

        ClearForm();
        ReloadObjects();
    }

    private void ClearForm()
    {
        NewTitle = string.Empty;
        NewAddress = string.Empty;
        NewAreaText = string.Empty;
        NewPriceText = string.Empty;
        NewOwnerName = string.Empty;
        NewOwnerPhone = string.Empty;
        SelectedStatusOption = StatusOptions.First();
    }

    private bool TryParseNumber(string text, out double result)
    {
        text = text.Replace(',', '.');

        return double.TryParse(
            text,
            NumberStyles.Any,
            CultureInfo.InvariantCulture,
            out result);
    }
}