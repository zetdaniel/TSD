using System.Collections.ObjectModel;
using System.Reactive;
using System.Reactive.Disposables;
using System.Reactive.Linq;
using AutoMapper;
using DynamicData;
using DynamicData.Binding;
using Prism.Events;
using ReactiveUI;
using ReactiveUI.Fody.Helpers;
using TSD.WPF.Models;
using TSD.WPF.Services;

namespace TSD.WPF.ViewModels;

/// <summary>
/// ViewModel para la lista de facturas.
/// Usa DynamicData SourceCache para colecciones reactivas thread-safe.
/// </summary>
public class FacturaListViewModel : ReactiveObject, IActivatableViewModel
{
    private readonly IApiService _apiService;
    private readonly IEventAggregator? _eventAggregator;
    private readonly IMapper? _mapper;

    // SourceCache para manejo thread-safe de colecciones
    private readonly SourceCache<Factura, int> _facturasCache = new(f => f.Id);
    private readonly SourceCache<Persona, int> _personasCache = new(p => p.Id);
    
    private readonly ReadOnlyObservableCollection<Factura> _facturas;
    private readonly ReadOnlyObservableCollection<Persona> _personas;
    
    private readonly ObservableAsPropertyHelper<bool> _isLoading;

    public FacturaListViewModel(
        IApiService apiService,
        IEventAggregator? eventAggregator = null,
        IMapper? mapper = null)
    {
        _apiService = apiService;
        _eventAggregator = eventAggregator;
        _mapper = mapper;
        Activator = new ViewModelActivator();

        // ========================================
        // DynamicData: Pipeline para facturas
        // ========================================
        _facturasCache
            .Connect()
            .Sort(SortExpressionComparer<Factura>.Descending(f => f.Fecha))
            .ObserveOn(RxApp.MainThreadScheduler)
            .Bind(out _facturas)
            .DisposeMany()
            .Subscribe();

        // ========================================
        // DynamicData: Pipeline para personas (filtro)
        // ========================================
        _personasCache
            .Connect()
            .Sort(SortExpressionComparer<Persona>.Ascending(p => p.NombreCompleto))
            .ObserveOn(RxApp.MainThreadScheduler)
            .Bind(out _personas)
            .DisposeMany()
            .Subscribe();

        // ========================================
        // Comandos
        // ========================================
        RefreshCommand = ReactiveCommand.CreateFromTask(LoadFacturasAsync);
        _isLoading = RefreshCommand.IsExecuting.ToProperty(this, x => x.IsLoading);

        LoadPersonasCommand = ReactiveCommand.CreateFromTask(LoadPersonasAsync);

        // Cargar facturas cuando cambia la persona seleccionada
        this.WhenAnyValue(x => x.SelectedPersonaId)
            .Where(id => id.HasValue)
            .Throttle(TimeSpan.FromMilliseconds(200))
            .ObserveOn(RxApp.MainThreadScheduler)
            .SelectMany(id => LoadFacturasByPersonaAsync(id!.Value))
            .Subscribe();

        // ========================================
        // Manejo de errores
        // ========================================
        RefreshCommand.ThrownExceptions
            .Subscribe(ex => ErrorMessage = $"Error al cargar: {ex.Message}");

        // ========================================
        // Activación
        // ========================================
        this.WhenActivated(disposables =>
        {
            RefreshCommand.Execute().Subscribe().DisposeWith(disposables);
            LoadPersonasCommand.Execute().Subscribe().DisposeWith(disposables);
        });
    }

    // ========================================
    // Propiedades
    // ========================================

    public ViewModelActivator Activator { get; }

    /// <summary>
    /// Colección de facturas ordenadas por fecha (read-only, thread-safe).
    /// </summary>
    public ReadOnlyObservableCollection<Factura> Facturas => _facturas;

    /// <summary>
    /// Colección de personas para el filtro (read-only, thread-safe).
    /// </summary>
    public ReadOnlyObservableCollection<Persona> Personas => _personas;

    [Reactive]
    public Factura? SelectedFactura { get; set; }

    [Reactive]
    public int? SelectedPersonaId { get; set; }

    [Reactive]
    public string? ErrorMessage { get; set; }

    public bool IsLoading => _isLoading.Value;

    // ========================================
    // Comandos
    // ========================================

    public ReactiveCommand<Unit, Unit> RefreshCommand { get; }
    public ReactiveCommand<Unit, Unit> LoadPersonasCommand { get; }

    // ========================================
    // Métodos privados
    // ========================================

    private async Task LoadFacturasAsync()
    {
        ErrorMessage = null;

        var facturas = await _apiService.GetFacturasAsync();
        
        _facturasCache.Edit(innerCache =>
        {
            innerCache.Clear();
            innerCache.AddOrUpdate(facturas);
        });
    }

    private async Task<Unit> LoadFacturasByPersonaAsync(int personaId)
    {
        ErrorMessage = null;

        var facturas = await _apiService.GetFacturasByPersonaAsync(personaId);
        
        _facturasCache.Edit(innerCache =>
        {
            innerCache.Clear();
            innerCache.AddOrUpdate(facturas);
        });

        return Unit.Default;
    }

    private async Task LoadPersonasAsync()
    {
        var personas = await _apiService.GetPersonasAsync();
        
        _personasCache.Edit(innerCache =>
        {
            innerCache.Clear();
            innerCache.AddOrUpdate(personas);
        });
    }
}
