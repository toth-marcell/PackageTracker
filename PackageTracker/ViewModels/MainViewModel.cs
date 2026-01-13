using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PackageTracker.Models;
using System;
using System.Collections.ObjectModel;
using System.IO;

namespace PackageTracker.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty]
    int id;
    [ObservableProperty]
    string name;
    [ObservableProperty]
    DateTimeOffset postDate = DateTimeOffset.Now;
    [ObservableProperty]
    string sourceCity;
    [ObservableProperty]
    string destinationCity;
    PackageState state;
    public PackageState State { get => state; set { state = value; OnPropertyChanged(); OnPropertyChanged(nameof(IsDaysLeftEnabled)); } }
    public bool IsDaysLeftEnabled => State != PackageState.Delivered;
    [ObservableProperty]
    int price;
    [ObservableProperty]
    int daysLeft;
    public ObservableCollection<Package> Packages { get; set; } = [];
    public RelayCommand SubmitFormCommand { get; set; }
    public RelayCommand CancelEditCommand { get; set; }
    public RelayCommand<string> SaveCommand { get; set; }
    public RelayCommand LoadCommand { get; set; }
    RelayCommand<Package> editCommand;
    Package? editingPackage;
    public Package? EditingPackage { get => editingPackage; set { editingPackage = value; OnPropertyChanged(); OnPropertyChanged(nameof(IsEditing)); OnPropertyChanged(nameof(SubmitFormText)); } }
    public bool IsEditing => editingPackage != null;
    public string SubmitFormText => IsEditing ? "Mentés" : "Hozzáadás";
    public event EventHandler<(string, string)> ShowMessageBox;
    MainModel model;
    public TopLevel topLevel;
    public MainViewModel(MainModel model)
    {
        this.model = model;
        this.model.LoadedPackage += (s, e) =>
        {
            e.EditCommand = editCommand;
            Packages.Add(e);
        };
        editCommand = new((p) =>
        {
            EditingPackage = p;
            Id = p.Id;
            Name = p.Name;
            PostDate = new DateTimeOffset(p.PostDate, TimeOnly.MinValue, TimeSpan.Zero);
            SourceCity = p.SourceCity;
            DestinationCity = p.DestinationCity;
            State = p.State;
            Price = p.Price;
            DaysLeft = p.DaysLeft;
        });
        SubmitFormCommand = new(() =>
        {
            try
            {
                if (IsEditing)
                {
                    EditingPackage.Name = Name;
                    EditingPackage.DestinationCity = DestinationCity;
                    EditingPackage.State = State;
                    EditingPackage.Price = Price;
                    if (State == PackageState.Delivered) EditingPackage.DaysLeft = 0;
                    else EditingPackage.DaysLeft = DaysLeft;
                    EditingPackage = null;
                }
                else
                {
                    Package package = new(Id, Name, DateOnly.FromDateTime(PostDate.Date), SourceCity, DestinationCity, State, Price, DaysLeft, editCommand);
                    Packages.Add(package);
                    model.Packages.Add(package);
                }
                ClearForm();
            }
            catch (Exception e)
            {
                ShowMessageBox?.Invoke(this, ("Hiba", e.Message));
            }
        });
        CancelEditCommand = new(() =>
        {
            EditingPackage = null;
            ClearForm();
        });
        SaveCommand = new(async (state) =>
        {
            var result = await topLevel.StorageProvider.SaveFilePickerAsync(new()
            {
                FileTypeChoices = [new("TSV file") { Patterns = ["*.tsv"] }],
                SuggestedFileName = "csomagok.tsv"
            });
            if (result != null)
            {
                Stream stream = await result.OpenWriteAsync();
                await model.SavePackages(stream, state == null ? null : (PackageState)(int.Parse(state)));
            }
        });
        LoadCommand = new(async () =>
        {
            var result = await topLevel.StorageProvider.OpenFilePickerAsync(new()
            {
                FileTypeFilter = [new("TSV file") { Patterns = ["*.tsv"] }],
                SuggestedFileName = "csomagok.tsv"
            });
            if (result.Count != 0)
            {
                Stream stream = await result[0].OpenReadAsync();
                await model.LoadPackages(stream);
            }
        });
    }
    public MainViewModel() { }
    void ClearForm()
    {
        Id = 0;
        Name = "";
        PostDate = DateTimeOffset.Now;
        SourceCity = "";
        DestinationCity = "";
        State = 0;
        Price = 0;
        DaysLeft = 0;
    }
}
