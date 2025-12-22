using System.Collections.ObjectModel;
using MauiApp1.Models;

namespace MauiApp1.Login;

public partial class LoginScreen : ContentPage
{
    public ObservableCollection<Ticket> TicketList { get; set; }

    public bool IsWashSelected { get; set; } = true;
    public bool IsLubeSelected { get; set; }

    public LoginScreen()
    {
        InitializeComponent();
        LoadWashQueue();
        BindingContext = this;
    }

    void OnWashQueueTapped(object sender, EventArgs e)
    {
        IsWashSelected = true;
        IsLubeSelected = false;
        LoadWashQueue();
        OnPropertyChanged(nameof(IsWashSelected));
        OnPropertyChanged(nameof(IsLubeSelected));
    }

    void OnLubeQueueTapped(object sender, EventArgs e)
    {
        IsWashSelected = false;
        IsLubeSelected = true;
        LoadLubeQueue();
        OnPropertyChanged(nameof(IsWashSelected));
        OnPropertyChanged(nameof(IsLubeSelected));
    }

    void LoadWashQueue()
    {
        TicketList = new ObservableCollection<Ticket>
        {
           new Ticket { TicketNo="#104", Time="11:10 AM", Name="Miss Meyer", Vehicle="2017 Chevrolet Cruze", Plate="NJK883", Services="Gold Wash, Brake Inspection", Status="In Progress" },
            new Ticket { TicketNo="#103", Time="11:00 AM", Name="Robert Johnson", Vehicle="2018 Honda City", Plate="ABC123", Services="Blue Wash, Ceramic", Status="Waiting" },

        };
        OnPropertyChanged(nameof(TicketList));
    }

    void LoadLubeQueue()
    {
        TicketList = new ObservableCollection<Ticket>
        {
            new Ticket { TicketNo="#101",Time="10:45 AM", Name="Lena",Vehicle="2019 Toyota Camry",Plate="JKL456", Services="Gold Wash" , Status="Waiting" },
            new Ticket { TicketNo="#101", Time="10:45 AM", Name="Lena Mayer", Vehicle="2019 Toyota Camry", Plate="JKL456", Services="Gold Wash",Bay="1", Status="Waiting" },
             new Ticket { TicketNo="#102", Time="10:50 AM", Name="Robin XYZ", Vehicle="2020 Ford Fusion", Plate="XYZ789", Services="Oil Change, Filter Replacement",Bay="2", Status="In Progress" },


        };
        OnPropertyChanged(nameof(TicketList));
    }
}

