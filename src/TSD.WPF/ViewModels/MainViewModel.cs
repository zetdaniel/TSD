using System.Reactive;
using System.Reactive.Disposables;
using System.Reactive.Linq;
using AutoMapper;
using Prism.Events;
using ReactiveUI;
using ReactiveUI.Fody.Helpers;
using TSD.WPF.Services;

namespace TSD.WPF.ViewModels;

/// <summary>
/// ViewModel principal de la aplicación.
/// Gestiona la navegación entre vistas usando ReactiveUI + Prism.
/// </summary>
public class MainViewModel : ReactiveObject, IActivatableViewModel
{
    private readonly IApiService _apiService;
    private readonly IEventAggregator? _eventAggregator;
    private readonly IMapper? _mapper;

    public MainViewModel(
        IApiService apiService,
        PersonaListViewModel personaListViewModel,
        PersonaFormViewModel personaFormViewModel,
        FacturaListViewModel facturaListViewModel,
        IEventAggregator? eventAggregator = null,
        IMapper? mapper = null)
    {
        _apiService = apiService;
        _eventAggregator = eventAggregator;
        _mapper = mapper;
        Activator = new ViewModelActivator();

        // ViewModels inyectados por Prism DI
        PersonaListViewModel = personaListViewModel;
        PersonaFormViewModel = personaFormViewModel;
        FacturaListViewModel = facturaListViewModel;

        // ========================================
        // Comandos de navegación
        // ========================================
        ShowPersonaListCommand = ReactiveCommand.Create(() => 
        {
            CurrentView = PersonaListViewModel;
            CurrentViewTitle = "Lista de Personas";
        });

        ShowPersonaFormCommand = ReactiveCommand.Create<Models.Persona?>(persona =>
        {
            PersonaFormViewModel.SetPersona(persona);
            CurrentView = PersonaFormViewModel;
            CurrentViewTitle = persona == null ? "Nueva Persona" : "Editar Persona";
        });

        ShowFacturaListCommand = ReactiveCommand.Create(() =>
        {
            CurrentView = FacturaListViewModel;
            CurrentViewTitle = "Lista de Facturas";
        });

        CheckConnectionCommand = ReactiveCommand.CreateFromTask(CheckConnectionAsync);

        // ========================================
        // Suscripciones a eventos de ViewModels
        // ========================================
        PersonaFormViewModel.PersonaSaved
            .ObserveOn(RxApp.MainThreadScheduler)
            .Subscribe(_ =>
            {
                CurrentView = PersonaListViewModel;
                CurrentViewTitle = "Lista de Personas";
                PersonaListViewModel.RefreshCommand.Execute().Subscribe();
            });

        PersonaFormViewModel.Cancelled
            .ObserveOn(RxApp.MainThreadScheduler)
            .Subscribe(_ =>
            {
                CurrentView = PersonaListViewModel;
                CurrentViewTitle = "Lista de Personas";
            });

        PersonaListViewModel.EditPersona
            .ObserveOn(RxApp.MainThreadScheduler)
            .Subscribe(persona => ShowPersonaFormCommand.Execute(persona).Subscribe());

        // ========================================
        // Vista inicial
        // ========================================
        CurrentView = PersonaListViewModel;
        CurrentViewTitle = "Lista de Personas";

        // Ejecutar verificación de conexión y carga inicial
        Observable.Return(Unit.Default)
            .ObserveOn(RxApp.MainThreadScheduler)
            .SelectMany(_ => CheckConnectionCommand.Execute())
            .Where(connected => connected)
            .SelectMany(_ => PersonaListViewModel.RefreshCommand.Execute())
            .Subscribe();

        // ========================================
        // Activación
        // ========================================
        this.WhenActivated(disposables =>
        {
            // Verificar conexión periódicamente
            Observable.Interval(TimeSpan.FromSeconds(30))
                .SelectMany(_ => CheckConnectionCommand.Execute())
                .Subscribe()
                .DisposeWith(disposables);
        });
    }

    // ========================================
    // Propiedades
    // ========================================

    public ViewModelActivator Activator { get; }

    [Reactive]
    public ReactiveObject CurrentView { get; set; } = null!;

    [Reactive]
    public string CurrentViewTitle { get; set; } = "TSD - Sistema de Gestión";

    [Reactive]
    public bool IsConnected { get; set; }

    [Reactive]
    public string ConnectionStatus { get; set; } = "Verificando conexión...";

    public PersonaListViewModel PersonaListViewModel { get; }
    public PersonaFormViewModel PersonaFormViewModel { get; }
    public FacturaListViewModel FacturaListViewModel { get; }

    // ========================================
    // Comandos
    // ========================================

    public ReactiveCommand<Unit, Unit> ShowPersonaListCommand { get; }
    public ReactiveCommand<Models.Persona?, Unit> ShowPersonaFormCommand { get; }
    public ReactiveCommand<Unit, Unit> ShowFacturaListCommand { get; }
    public ReactiveCommand<Unit, bool> CheckConnectionCommand { get; }

    // ========================================
    // Métodos privados
    // ========================================

    private async Task<bool> CheckConnectionAsync()
    {
        try
        {
            IsConnected = await _apiService.CheckHealthAsync();
            ConnectionStatus = IsConnected ? "Conectado" : "Desconectado";
            return IsConnected;
        }
        catch
        {
            IsConnected = false;
            ConnectionStatus = "Error de conexión";
            return false;
        }
    }
}
