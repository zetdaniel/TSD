using System.Windows.Controls;
using ReactiveUI;
using TSD.WPF.ViewModels;

namespace TSD.WPF.Views;

/// <summary>
/// Vista de lista de personas.
/// </summary>
public partial class PersonaListView : UserControl, IViewFor<PersonaListViewModel>
{
    public PersonaListView()
    {
        InitializeComponent();
        
        this.WhenActivated(disposables =>
        {
            // Suscripciones adicionales si es necesario
        });
    }

    public PersonaListViewModel? ViewModel
    {
        get => DataContext as PersonaListViewModel;
        set => DataContext = value;
    }

    object? IViewFor.ViewModel
    {
        get => ViewModel;
        set => ViewModel = value as PersonaListViewModel;
    }
}
