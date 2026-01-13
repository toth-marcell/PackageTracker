using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PackageTracker.Models
{
    public partial class Package : ObservableObject
    {
        [ObservableProperty]
        int id;
        [ObservableProperty]
        string name;
        [ObservableProperty]
        DateOnly postDate;
        [ObservableProperty]
        string sourceCity;
        [ObservableProperty]
        string destinationCity;
        [ObservableProperty]
        PackageState state;
        public string StateString => State switch
        {
            PackageState.Processing => "Feldolgozás alatt",
            PackageState.Delivering => "Kiszállítás alatt",
            PackageState.Delivered => "Kiszállítva",
            PackageState.Deleted => "Törölve",
        };
        int price;
        public int Price { get => price; set { if (value < 1) throw new Exception("Az ár nem lehet 1-nél kisebb!"); price = value; OnPropertyChanged(); } }
        [ObservableProperty]
        int daysLeft;
        [ObservableProperty]
        RelayCommand<Package> editCommand;
        public Package(int id, string name, DateOnly postDate, string sourceCity, string destinationCity, PackageState state, int price, int daysLeft, RelayCommand<Package> editCommand = null)
        {
            Id = id;
            Name = name;
            PostDate = postDate;
            SourceCity = sourceCity;
            DestinationCity = destinationCity;
            State = state;
            Price = price;
            if (State == PackageState.Delivered) DaysLeft = 0;
            else DaysLeft = daysLeft;
            EditCommand = editCommand;
        }
    }
    public enum PackageState
    {
        Processing,
        Delivering,
        Delivered,
        Deleted,
    }
}
