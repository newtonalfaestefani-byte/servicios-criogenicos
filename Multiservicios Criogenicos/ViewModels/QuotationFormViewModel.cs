using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;

namespace Multiservicios_Criogenicos.ViewModels;

public partial class QuotationFormViewModel : ViewModelBase
{
    [ObservableProperty]
    public partial string ProjectTitle { get; set; } = "Partes internas de tubo CUEIS en el resonador magnético";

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
    public partial string Note { get; set; } =
        "El servicio contempla el suministro de 1 metro de tubería, la realización de corte a 45°, proceso de soldadura TIG en el tubo del resonador, así como soldadura TIG adicional en tubería de 8 pulgadas; incluye la totalidad de los materiales requeridos para la instalación final.";

    [ObservableProperty]
    public partial string Attention { get; set; } =
        "Estimados señores,\nEn atención a su requerimiento, la presente propuesta contempla todos los materiales, insumos y mano de obra para el desarrollo del trabajo.";

    public event Action? ReturnToDashboardRequested;

    [RelayCommand]
    private void ReturnToDashboard()
    {
        ReturnToDashboardRequested?.Invoke();
    }
}
