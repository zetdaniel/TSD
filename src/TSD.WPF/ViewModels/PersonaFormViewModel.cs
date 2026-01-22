using System.Reactive;
using System.Reactive.Disposables;
using System.Reactive.Linq;
using System.Reactive.Subjects;
using AutoMapper;
using FluentValidation;
using Prism.Events;
using ReactiveUI;
using ReactiveUI.Fody.Helpers;
using ReactiveUI.Validation.Extensions;
using ReactiveUI.Validation.Helpers;
using TSD.WPF.Models;
using TSD.WPF.Services;

namespace TSD.WPF.ViewModels;

/// <summary>
/// ViewModel para el formulario de persona con validación usando FluentValidation.
/// Integra ReactiveUI.Validation con FluentValidation para validaciones centralizadas.
/// </summary>
public class PersonaFormViewModel : ReactiveValidationObject, IActivatableViewModel
{
    private readonly IApiService _apiService;
    private readonly IEventAggregator? _eventAggregator;
    private readonly IMapper? _mapper;
    private readonly IValidator<CreatePersonaRequest>? _createValidator;
    private readonly IValidator<UpdatePersonaRequest>? _updateValidator;
    
    private readonly Subject<Persona> _personaSavedSubject = new();
    private readonly Subject<Unit> _cancelledSubject = new();
    private readonly ObservableAsPropertyHelper<bool> _isSaving;
    private readonly ObservableAsPropertyHelper<bool> _hasErrors;
    private int? _editingPersonaId;

    public PersonaFormViewModel(
        IApiService apiService,
        IEventAggregator? eventAggregator = null,
        IMapper? mapper = null,
        IValidator<CreatePersonaRequest>? createValidator = null,
        IValidator<UpdatePersonaRequest>? updateValidator = null)
    {
        _apiService = apiService;
        _eventAggregator = eventAggregator;
        _mapper = mapper;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
        Activator = new ViewModelActivator();

        // ============================================
        // Configurar validaciones reactivas
        // ============================================

        // Validación de Nombre (obligatorio, mínimo 2 caracteres)
        this.ValidationRule(
            vm => vm.Nombre,
            name => !string.IsNullOrWhiteSpace(name),
            "El nombre es obligatorio");

        this.ValidationRule(
            vm => vm.Nombre,
            name => string.IsNullOrWhiteSpace(name) || name.Length >= 2,
            "El nombre debe tener al menos 2 caracteres");

        this.ValidationRule(
            vm => vm.Nombre,
            name => string.IsNullOrWhiteSpace(name) || name.Length <= 100,
            "El nombre no puede exceder 100 caracteres");

        // Validación de Apellido Paterno (obligatorio, mínimo 2 caracteres)
        this.ValidationRule(
            vm => vm.ApellidoPaterno,
            apellido => !string.IsNullOrWhiteSpace(apellido),
            "El apellido paterno es obligatorio");

        this.ValidationRule(
            vm => vm.ApellidoPaterno,
            apellido => string.IsNullOrWhiteSpace(apellido) || apellido.Length >= 2,
            "El apellido paterno debe tener al menos 2 caracteres");

        this.ValidationRule(
            vm => vm.ApellidoPaterno,
            apellido => string.IsNullOrWhiteSpace(apellido) || apellido.Length <= 100,
            "El apellido paterno no puede exceder 100 caracteres");

        // Validación de Apellido Materno (opcional, máximo 100 caracteres)
        this.ValidationRule(
            vm => vm.ApellidoMaterno,
            apellido => string.IsNullOrEmpty(apellido) || apellido.Length <= 100,
            "El apellido materno no puede exceder 100 caracteres");

        // Validación de Identificación (obligatorio)
        this.ValidationRule(
            vm => vm.Identificacion,
            id => !string.IsNullOrWhiteSpace(id),
            "La identificación es obligatoria");

        this.ValidationRule(
            vm => vm.Identificacion,
            id => string.IsNullOrWhiteSpace(id) || id.Length <= 50,
            "La identificación no puede exceder 50 caracteres");

        // Propiedad HasErrors basada en el contexto de validación
        _hasErrors = ValidationContext.Valid
            .Select(valid => !valid)
            .ToProperty(this, x => x.HasErrors);

        // ============================================
        // Comandos
        // ============================================

        // El comando Save solo está habilitado cuando el formulario es válido
        var canSave = ValidationContext.Valid;

        SaveCommand = ReactiveCommand.CreateFromTask(SavePersonaAsync, canSave);
        _isSaving = SaveCommand.IsExecuting.ToProperty(this, x => x.IsSaving);

        CancelCommand = ReactiveCommand.Create(() => _cancelledSubject.OnNext(Unit.Default));

        ClearCommand = ReactiveCommand.Create(ClearForm);

        // Manejar errores
        SaveCommand.ThrownExceptions
            .Subscribe(ex => ErrorMessage = ex.Message);

        // Limpiar mensaje de error al cambiar campos
        this.WhenAnyValue(x => x.Nombre, x => x.ApellidoPaterno, x => x.Identificacion)
            .Subscribe(_ => ErrorMessage = null);

        // Activación
        this.WhenActivated(disposables =>
        {
            Disposable.Empty.DisposeWith(disposables);
        });
    }

    public ViewModelActivator Activator { get; }

    // ============================================
    // Propiedades del formulario
    // ============================================

    [Reactive]
    public string Nombre { get; set; } = string.Empty;

    [Reactive]
    public string ApellidoPaterno { get; set; } = string.Empty;

    [Reactive]
    public string? ApellidoMaterno { get; set; }

    [Reactive]
    public string Identificacion { get; set; } = string.Empty;

    [Reactive]
    public string? ErrorMessage { get; set; }

    [Reactive]
    public string? SuccessMessage { get; set; }

    [Reactive]
    public bool IsEditing { get; set; }

    public bool IsSaving => _isSaving.Value;
    public new bool HasErrors => _hasErrors.Value;

    public string FormTitle => IsEditing ? "Editar Persona" : "Nueva Persona";

    // ============================================
    // Observables para comunicación con el padre
    // ============================================

    public IObservable<Persona> PersonaSaved => _personaSavedSubject.AsObservable();
    public IObservable<Unit> Cancelled => _cancelledSubject.AsObservable();

    // ============================================
    // Comandos
    // ============================================

    public ReactiveCommand<Unit, Unit> SaveCommand { get; }
    public ReactiveCommand<Unit, Unit> CancelCommand { get; }
    public ReactiveCommand<Unit, Unit> ClearCommand { get; }

    // ============================================
    // Métodos
    // ============================================

    /// <summary>
    /// Establece los datos de una persona para edición.
    /// Si persona es null, se prepara para crear una nueva.
    /// </summary>
    public void SetPersona(Persona? persona)
    {
        ClearForm();

        if (persona != null)
        {
            _editingPersonaId = persona.Id;
            Nombre = persona.Nombre;
            ApellidoPaterno = persona.ApellidoPaterno;
            ApellidoMaterno = persona.ApellidoMaterno;
            Identificacion = persona.Identificacion;
            IsEditing = true;
        }
        else
        {
            _editingPersonaId = null;
            IsEditing = false;
        }

        this.RaisePropertyChanged(nameof(FormTitle));
    }

    private void ClearForm()
    {
        _editingPersonaId = null;
        Nombre = string.Empty;
        ApellidoPaterno = string.Empty;
        ApellidoMaterno = null;
        Identificacion = string.Empty;
        IsEditing = false;
        ErrorMessage = null;
        SuccessMessage = null;
        this.RaisePropertyChanged(nameof(FormTitle));
    }

    private async Task SavePersonaAsync()
    {
        ErrorMessage = null;
        SuccessMessage = null;

        try
        {
            Persona result;

            if (IsEditing && _editingPersonaId.HasValue)
            {
                // Actualizar persona existente
                var updateRequest = new UpdatePersonaRequest
                {
                    Nombre = Nombre.Trim(),
                    ApellidoPaterno = ApellidoPaterno.Trim(),
                    ApellidoMaterno = string.IsNullOrWhiteSpace(ApellidoMaterno) ? null : ApellidoMaterno.Trim(),
                    Identificacion = Identificacion.Trim()
                };

                // Validar con FluentValidation si está disponible
                if (_updateValidator != null)
                {
                    var validationResult = await _updateValidator.ValidateAsync(updateRequest);
                    if (!validationResult.IsValid)
                    {
                        ErrorMessage = string.Join("\n", validationResult.Errors.Select(e => e.ErrorMessage));
                        return;
                    }
                }

                result = await _apiService.UpdatePersonaAsync(_editingPersonaId.Value, updateRequest);
                SuccessMessage = "Persona actualizada exitosamente";
            }
            else
            {
                // Crear nueva persona
                var createRequest = new CreatePersonaRequest
                {
                    Nombre = Nombre.Trim(),
                    ApellidoPaterno = ApellidoPaterno.Trim(),
                    ApellidoMaterno = string.IsNullOrWhiteSpace(ApellidoMaterno) ? null : ApellidoMaterno.Trim(),
                    Identificacion = Identificacion.Trim()
                };

                // Validar con FluentValidation si está disponible
                if (_createValidator != null)
                {
                    var validationResult = await _createValidator.ValidateAsync(createRequest);
                    if (!validationResult.IsValid)
                    {
                        ErrorMessage = string.Join("\n", validationResult.Errors.Select(e => e.ErrorMessage));
                        return;
                    }
                }

                result = await _apiService.CreatePersonaAsync(createRequest);
                SuccessMessage = "Persona creada exitosamente";
            }

            _personaSavedSubject.OnNext(result);
        }
        catch (InvalidOperationException ex)
        {
            ErrorMessage = ex.Message;
            throw;
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Error inesperado: {ex.Message}";
            throw;
        }
    }
}
