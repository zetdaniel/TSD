using System.Net.Http;
using System.Windows;
using AutoMapper;
using DryIoc;
using FluentValidation;
using Microsoft.Extensions.Logging;
using Prism.DryIoc;
using Prism.Events;
using Prism.Ioc;
using ReactiveUI;
using Serilog;
using Splat;
using TSD.WPF.Mapping;
using TSD.WPF.Models;
using TSD.WPF.Services;
using TSD.WPF.Validators;
using TSD.WPF.ViewModels;
using TSD.WPF.Views;

namespace TSD.WPF;

/// <summary>
/// Punto de entrada de la aplicación WPF con Prism.
/// Usa PrismApplication para DI, navegación y eventos.
/// </summary>
public partial class App : PrismApplication
{
    private static IContainer? _container;

    public App()
    {
        // Configurar Serilog
        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Debug()
            .WriteTo.Console()
            .WriteTo.File("logs/tsd-wpf-.log", rollingInterval: RollingInterval.Day)
            .CreateLogger();

        // Inicializar ReactiveUI para WPF
        Locator.CurrentMutable.InitializeReactiveUI();
    }

    /// <summary>
    /// Obtiene un servicio del contenedor de Prism.
    /// </summary>
    public static T GetService<T>() where T : class
    {
        return _container?.Resolve<T>() 
            ?? throw new InvalidOperationException($"Service {typeof(T).Name} not found");
    }

    /// <summary>
    /// Crea la ventana principal (Shell).
    /// </summary>
    protected override Window CreateShell()
    {
        return Container.Resolve<MainWindow>();
    }

    /// <summary>
    /// Registra todos los tipos en el contenedor DI de Prism.
    /// </summary>
    protected override void RegisterTypes(IContainerRegistry containerRegistry)
    {
        // Guardar referencia al contenedor DryIoc para acceso estático
        _container = containerRegistry.GetContainer();

        // ========================================
        // Logging
        // ========================================
        var loggerFactory = LoggerFactory.Create(builder =>
        {
            builder.ClearProviders();
            builder.AddSerilog(dispose: true);
        });
        containerRegistry.RegisterInstance<ILoggerFactory>(loggerFactory);
        containerRegistry.RegisterSingleton(typeof(ILogger<>), typeof(Logger<>));

        // ========================================
        // AutoMapper
        // ========================================
        var mapperConfig = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<MappingProfile>();
        });
        var mapper = mapperConfig.CreateMapper();
        containerRegistry.RegisterInstance<IMapper>(mapper);

        // ========================================
        // FluentValidation
        // ========================================
        containerRegistry.Register<IValidator<CreatePersonaRequest>, CreatePersonaValidator>();
        containerRegistry.Register<IValidator<UpdatePersonaRequest>, UpdatePersonaValidator>();
        containerRegistry.Register<IValidator<CreateFacturaRequest>, CreateFacturaValidator>();

        // ========================================
        // HTTP Client y Servicios
        // ========================================
        var httpClient = new HttpClient
        {
            BaseAddress = new Uri("http://localhost:5000/"),
            Timeout = TimeSpan.FromSeconds(30)
        };
        httpClient.DefaultRequestHeaders.Add("Accept", "application/json");
        containerRegistry.RegisterInstance(httpClient);
        containerRegistry.RegisterSingleton<IApiService, ApiService>();

        // ========================================
        // Prism Event Aggregator (ya registrado por Prism)
        // ========================================
        // IEventAggregator está disponible automáticamente

        // ========================================
        // ViewModels
        // ========================================
        containerRegistry.RegisterForNavigation<MainWindow, MainViewModel>();
        containerRegistry.RegisterForNavigation<PersonaListView, PersonaListViewModel>();
        containerRegistry.RegisterForNavigation<PersonaFormView, PersonaFormViewModel>();
        containerRegistry.RegisterForNavigation<FacturaListView, FacturaListViewModel>();

        Log.Information("Servicios registrados en el contenedor Prism");
    }

    /// <summary>
    /// Configuración después de inicializar.
    /// </summary>
    protected override void OnInitialized()
    {
        base.OnInitialized();

        // Capturar excepciones no manejadas
        AppDomain.CurrentDomain.UnhandledException += (s, args) =>
        {
            var ex = args.ExceptionObject as Exception;
            var errorLog = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] FATAL AppDomain Exception:\n{ex?.Message}\n\nStack Trace:\n{ex?.StackTrace}\n\nInner Exception:\n{ex?.InnerException?.Message}\n{ex?.InnerException?.StackTrace}\n\n";
            System.IO.File.AppendAllText(@"c:\Users\User\Documents\TSD\error_log.txt", errorLog);
            Log.Fatal(ex, "Excepción no manejada en AppDomain");
        };

        DispatcherUnhandledException += (s, args) =>
        {
            var errorLog = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] ERROR Dispatcher Exception:\n{args.Exception.Message}\n\nStack Trace:\n{args.Exception.StackTrace}\n\nInner Exception:\n{args.Exception.InnerException?.Message}\n{args.Exception.InnerException?.StackTrace}\n\n";
            System.IO.File.AppendAllText(@"c:\Users\User\Documents\TSD\error_log.txt", errorLog);
            Log.Error(args.Exception, "Excepción no manejada en Dispatcher");
            args.Handled = true;
        };

        Log.Information("TSD WPF Client iniciado con Prism");
    }

    protected override void OnExit(ExitEventArgs e)
    {
        Log.Information("TSD WPF Client cerrado");
        Log.CloseAndFlush();
        base.OnExit(e);
    }
}
