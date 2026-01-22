using System.Windows.Controls;
using ReactiveUI;
using TSD.WPF.ViewModels;

namespace TSD.WPF.Views;

/// <summary>
/// Vista del formulario de persona.
/// </summary>
public partial class PersonaFormView : UserControl, IViewFor<PersonaFormViewModel>
{
    public PersonaFormView()
    {
        InitializeComponent();
        
        this.WhenActivated(disposables =>
        {
            // Suscripciones adicionales si es necesario
        });
    }

    public PersonaFormViewModel? ViewModel
    {
        get => DataContext as PersonaFormViewModel;
        set => DataContext = value;
    }

    object? IViewFor.ViewModel
    {
        get => ViewModel;
        set => ViewModel = value as PersonaFormViewModel;
    }
}
