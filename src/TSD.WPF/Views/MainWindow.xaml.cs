using System.Windows;
using ReactiveUI;
using TSD.WPF.ViewModels;

namespace TSD.WPF.Views;

/// <summary>
/// Ventana principal de la aplicación con Prism.
/// </summary>
public partial class MainWindow : Window, IViewFor<MainViewModel>
{
    public MainWindow(MainViewModel viewModel)
    {
        InitializeComponent();
        
        // El ViewModel se inyecta por Prism DI
        ViewModel = viewModel;
        
        // Activar el ViewModel cuando la ventana esté lista
        Loaded += MainWindow_Loaded;
    }

    private void MainWindow_Loaded(object sender, RoutedEventArgs e)
    {
        // Activar el ViewModel
        this.WhenActivated(disposables =>
        {
            // Cualquier suscripción adicional aquí
        });
    }

    public MainViewModel? ViewModel
    {
        get => DataContext as MainViewModel;
        set => DataContext = value;
    }

    object? IViewFor.ViewModel
    {
        get => ViewModel;
        set => ViewModel = value as MainViewModel;
    }
}
