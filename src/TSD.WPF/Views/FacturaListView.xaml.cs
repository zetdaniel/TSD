using System.Windows.Controls;
using ReactiveUI;
using TSD.WPF.ViewModels;

namespace TSD.WPF.Views;

/// <summary>
/// Vista de lista de facturas.
/// </summary>
public partial class FacturaListView : UserControl, IViewFor<FacturaListViewModel>
{
    public FacturaListView()
    {
        InitializeComponent();
        
        this.WhenActivated(disposables =>
        {
            // Suscripciones adicionales si es necesario
        });
    }

    public FacturaListViewModel? ViewModel
    {
        get => DataContext as FacturaListViewModel;
        set => DataContext = value;
    }

    object? IViewFor.ViewModel
    {
        get => ViewModel;
        set => ViewModel = value as FacturaListViewModel;
    }
}
