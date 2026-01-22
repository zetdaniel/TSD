using System.Collections.ObjectModel;
using System.Reactive;
using System.Reactive.Disposables;
using System.Reactive.Linq;
using System.Reactive.Subjects;
using AutoMapper;
using DynamicData;
using DynamicData.Binding;
using FluentValidation;
using Prism.Events;
using ReactiveUI;
using ReactiveUI.Fody.Helpers;
using TSD.WPF.Models;
using TSD.WPF.Services;

namespace TSD.WPF.ViewModels;

/// <summary>
/// ViewModel para la lista de personas.
/// Usa DynamicData SourceCache para colecciones reactivas thread-safe.
/// </summary>
public class PersonaListViewModel : ReactiveObject, IActivatableViewModel
{
    private readonly IApiService _apiService;
    private readonly IEventAggregator? _eventAggregator;
    private readonly IMapper? _mapper;
    
    // SourceCache para manejo thread-safe de colecciones
    private readonly SourceCache<Persona, int> _personasCache = new(p => p.Id);
    private readonly ReadOnlyObservableCollection<Persona> _filteredPersonas;
    
    private readonly Subject<Persona> _editPersonaSubject = new();
    private readonly ObservableAsPropertyHelper<bool> _isLoading;

    public PersonaListViewModel(
        IApiService apiService,
        IEventAggregator? eventAggregator = null,
        IMapper? mapper = null)
    {
        _apiService = apiService;
        _eventAggregator = eventAggregator;
        _mapper = mapper;
        Activator = new ViewModelActivator();

        // ========================================
        // DynamicData: Configurar pipeline reactivo
        // ========================================
        var filterPredicate = this.WhenAnyValue(x => x.SearchText)
            .Throttle(TimeSpan.FromMilliseconds(300))
            .Select(CreateFilter);

        _personasCache
            .Connect()
            .Filter(filterPredicate)
            .Sort(SortExpressionComparer<Persona>.Ascending(p => p.ApellidoPaterno)
                .ThenByAscending(p => p.Nombre))
            .ObserveOn(RxApp.MainThreadScheduler)
            .Bind(out _filteredPersonas)
            .DisposeMany()
            .Subscribe();

        // ========================================
        // Comandos
        // ========================================
        RefreshCommand = ReactiveCommand.CreateFromTask(LoadPersonasAsync);
        _isLoading = RefreshCommand.IsExecuting.ToProperty(this, x => x.IsLoading);

        var canDelete = this.WhenAnyValue(x => x.SelectedPersona)
            .Select(p => p != null);

        DeleteCommand = ReactiveCommand.CreateFromTask(DeleteSelectedPersonaAsync, canDelete);

        var canEdit = this.WhenAnyValue(x => x.SelectedPersona)
            .Select(p => p != null);

        EditCommand = ReactiveCommand.Create(
            () => 
            {
                if (SelectedPersona != null)
                    _editPersonaSubject.OnNext(SelectedPersona);
            },
            canEdit);

        NewPersonaCommand = ReactiveCommand.Create(() => _editPersonaSubject.OnNext(null!));

        // ========================================
        // Manejo de errores
        // ========================================
        RefreshCommand.ThrownExceptions
            .Subscribe(ex => ErrorMessage = $"Error al cargar: {ex.Message}");

        DeleteCommand.ThrownExceptions
            .Subscribe(ex => ErrorMessage = $"Error al eliminar: {ex.Message}");

        // ========================================
        // Activación
        // ========================================
        this.WhenActivated(disposables =>
        {
            RefreshCommand.Execute().Subscribe().DisposeWith(disposables);
        });
    }

    // ========================================
    // Propiedades
    // ========================================

    public ViewModelActivator Activator { get; }

    /// <summary>
    /// Colección filtrada y ordenada de personas (read-only, thread-safe).
    /// </summary>
    public ReadOnlyObservableCollection<Persona> FilteredPersonas => _filteredPersonas;

    /// <summary>
    /// Total de personas en cache (sin filtrar).
    /// </summary>
    public int TotalPersonas => _personasCache.Count;

    [Reactive]
    public Persona? SelectedPersona { get; set; }

    [Reactive]
    public string SearchText { get; set; } = string.Empty;

    [Reactive]
    public string? ErrorMessage { get; set; }

    [Reactive]
    public string? SuccessMessage { get; set; }

    public bool IsLoading => _isLoading.Value;

    public IObservable<Persona> EditPersona => _editPersonaSubject.AsObservable();

    // ========================================
    // Comandos
    // ========================================

    public ReactiveCommand<Unit, Unit> RefreshCommand { get; }
    public ReactiveCommand<Unit, Unit> DeleteCommand { get; }
    public ReactiveCommand<Unit, Unit> EditCommand { get; }
    public ReactiveCommand<Unit, Unit> NewPersonaCommand { get; }

    // ========================================
    // Métodos privados
    // ========================================

    /// <summary>
    /// Crea el predicado de filtro basado en el texto de búsqueda.
    /// </summary>
    private Func<Persona, bool> CreateFilter(string? searchText)
    {
        if (string.IsNullOrWhiteSpace(searchText))
            return _ => true;

        return p =>
            p.Nombre.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
            p.ApellidoPaterno.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
            (p.ApellidoMaterno?.Contains(searchText, StringComparison.OrdinalIgnoreCase) ?? false) ||
            p.Identificacion.Contains(searchText, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Carga las personas desde la API y actualiza el SourceCache.
    /// Thread-safe: el SourceCache maneja la sincronización automáticamente.
    /// </summary>
    private async Task LoadPersonasAsync()
    {
        ErrorMessage = null;
        SuccessMessage = null;

        var personas = await _apiService.GetPersonasAsync();
        
        // DynamicData maneja thread-safety automáticamente
        _personasCache.Edit(innerCache =>
        {
            innerCache.Clear();
            innerCache.AddOrUpdate(personas);
        });

        this.RaisePropertyChanged(nameof(TotalPersonas));
    }

    /// <summary>
    /// Elimina la persona seleccionada.
    /// </summary>
    private async Task DeleteSelectedPersonaAsync()
    {
        if (SelectedPersona == null) return;

        ErrorMessage = null;
        SuccessMessage = null;

        var personaName = SelectedPersona.NombreCompleto;
        var personaId = SelectedPersona.Id;
        
        var result = await _apiService.DeletePersonaAsync(personaId);

        if (result)
        {
            // Remover del cache (actualiza automáticamente la UI)
            _personasCache.Remove(personaId);
            SuccessMessage = $"Persona '{personaName}' eliminada exitosamente";
            this.RaisePropertyChanged(nameof(TotalPersonas));
        }
        else
        {
            ErrorMessage = "No se pudo eliminar la persona";
        }
    }
}
