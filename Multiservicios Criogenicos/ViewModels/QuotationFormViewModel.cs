using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;

namespace Multiservicios_Criogenicos.ViewModels;

public partial class QuotationFormViewModel : ViewModelBase
{
    [ObservableProperty]
    public partial string ProjectTitle { get; set; } = "";

    [ObservableProperty]
    public partial string ClientName { get; set; } = "";

    [ObservableProperty]
    public partial string QuoteDate { get; set; } = DateTime.Now.ToString("dd/MM/yyyy");

    [ObservableProperty]
    public partial string EstimatedDuration { get; set; } = "";

    [ObservableProperty]
    public partial string MaterialsAndWork { get; set; } = "";

    [ObservableProperty]
    public partial string TotalAmount { get; set; } = "";

    [ObservableProperty]
    public partial string Note { get; set; } = "";

    [ObservableProperty]
    public partial string Attention { get; set; } = "";

    public event Action? ReturnToDashboardRequested;

    [RelayCommand]
    private void ReturnToDashboard()
    {
        ReturnToDashboardRequested?.Invoke();
    }
}
