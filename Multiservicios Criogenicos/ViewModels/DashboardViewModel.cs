using CommunityToolkit.Mvvm.Input;
using System;

namespace Multiservicios_Criogenicos.ViewModels;

public partial class DashboardViewModel : ViewModelBase
{
    public string RolActual { get; } = "Usuario";

    public event Action? OpenQuotationRequested;

    [RelayCommand]
    private void OpenQuotation()
    {
        OpenQuotationRequested?.Invoke();
    }
}
