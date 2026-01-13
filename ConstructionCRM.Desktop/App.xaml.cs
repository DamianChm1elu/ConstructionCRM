using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ConstructionCRM.Desktop.ViewModels;
using ConstructionCRM.Data;
using ConstructionCRM.Services;
using Microsoft.EntityFrameworkCore;
// using NavigationService = ConstructionCRM.Desktop.Services.NavigationService; // Placeholder for future service

namespace ConstructionCRM.Desktop;

public partial class App : Application
{
    public static IHost? AppHost { get; private set; }

    public App()
    {
        InitializeComponent();

        var culture = new System.Globalization.CultureInfo("pl-PL");
        System.Globalization.CultureInfo.DefaultThreadCurrentCulture = culture;
        System.Globalization.CultureInfo.DefaultThreadCurrentUICulture = culture;
        FrameworkElement.LanguageProperty.OverrideMetadata(typeof(FrameworkElement), new FrameworkPropertyMetadata(
            System.Windows.Markup.XmlLanguage.GetLanguage(System.Globalization.CultureInfo.CurrentCulture.IetfLanguageTag)));

        AppHost = Host.CreateDefaultBuilder()
            .ConfigureServices((context, services) =>
            {
                // Core Services
                services.AddDbContext<ConstructionContext>(options => { }, ServiceLifetime.Transient);
                services.AddSingleton<ConstructionCRM.Services.AuthService>();
                services.AddSingleton<ConstructionCRM.Repositories.IOrderRepository, ConstructionCRM.Repositories.OrderRepository>();
                services.AddSingleton<ConstructionCRM.Repositories.ICustomerRepository, ConstructionCRM.Repositories.CustomerRepository>();
                services.AddSingleton<ConstructionCRM.Repositories.IInventoryRepository, ConstructionCRM.Repositories.InventoryRepository>();
                services.AddSingleton<ConstructionCRM.Repositories.IInstallationTaskRepository, ConstructionCRM.Repositories.InstallationTaskRepository>();
                services.AddSingleton<ConstructionCRM.Repositories.IReportRepository, ConstructionCRM.Repositories.ReportRepository>();
                services.AddSingleton<ConstructionCRM.Repositories.IOrderDocumentRepository, ConstructionCRM.Repositories.OrderDocumentRepository>();
                services.AddSingleton<TeamService>();
                services.AddSingleton<PasswordService>();
                services.AddSingleton<ChatService>();
                services.AddSingleton<GpsService>();

                // Desktop Services
                services.AddSingleton<ConstructionCRM.Desktop.Services.PdfService>();
                services.AddSingleton<ConstructionCRM.Desktop.Services.OrderFileService>();
                // services.AddSingleton<INavigationService, NavigationService>();

                // Views and ViewModels
                services.AddSingleton<MainViewModel>();
                services.AddSingleton<LoginViewModel>();
                services.AddTransient<DashboardViewModel>();
                services.AddSingleton<OrdersViewModel>(); // Singleton to keep state
                services.AddTransient<OrderEditorViewModel>(); // Transient form
                services.AddTransient<OrderDetailsViewModel>(); // Transient details view
                services.AddSingleton<CustomersViewModel>(); // Singleton to keep state
                services.AddTransient<CustomerEditorViewModel>(); // Transient form
                services.AddTransient<InventoryViewModel>();
                services.AddTransient<ScheduleViewModel>();
                services.AddTransient<ScheduleEditorViewModel>();
                services.AddTransient<ReportsViewModel>();
                services.AddTransient<InventoryEditorViewModel>();
                
                services.AddTransient<UsersViewModel>();
                services.AddTransient<TeamsViewModel>();
                services.AddTransient<TeamEditorViewModel>();
                services.AddTransient<ChatViewModel>();
                services.AddTransient<ChatViewModel>();
                services.AddTransient<GpsViewModel>();
                
                services.AddSingleton<ConstructionCRM.Repositories.IWorkLogRepository, ConstructionCRM.Repositories.WorkLogRepository>();
                services.AddTransient<WorkTimeViewModel>();
                
                services.AddSingleton<MainWindow>();
                services.AddSingleton<MainWindow>();
            })
            .Build();
    }

    protected override async void OnStartup(StartupEventArgs e)
    {
        // Global Exception Handling
        DispatcherUnhandledException += (sender, args) =>
        {
            MessageBox.Show($"Wystąpił nieoczekiwany błąd:\n{args.Exception.Message}\n\nStack:\n{args.Exception.StackTrace}",
                            "Błąd Krytyczny", MessageBoxButton.OK, MessageBoxImage.Error);
            args.Handled = true;
        };

        TaskScheduler.UnobservedTaskException += (sender, args) =>
        {
             MessageBox.Show($"Błąd w tle:\n{args.Exception.Message}",
                            "Błąd Tła", MessageBoxButton.OK, MessageBoxImage.Error);
             args.SetObserved();
        };

        await AppHost!.StartAsync();

        try
        {
             // Automatyczna migracja bazy danych
            using (var scope = AppHost.Services.CreateScope())
            {
                var dbContext = scope.ServiceProvider.GetRequiredService<ConstructionContext>();
                
                try
                {
                    dbContext.Database.Migrate();
                }
                catch (Exception migrationEx)
                {
                    string errorDetails = $"Błąd migracji bazy danych:\n\n" +
                                        $"Wiadomość: {migrationEx.Message}\n\n" +
                                        $"Typ: {migrationEx.GetType().Name}\n\n";
                    
                    if (migrationEx.InnerException != null)
                    {
                        errorDetails += $"\nInner Exception:\n{migrationEx.InnerException.Message}\n\n";
                        
                        if (migrationEx.InnerException.InnerException != null)
                        {
                            errorDetails += $"\nInner Inner Exception:\n{migrationEx.InnerException.InnerException.Message}";
                        }
                    }
                    
                    
                    // LOGOWANIE BŁĘDU DO PLIKU
                    try { 
                        System.IO.File.WriteAllText("migration_error.txt", errorDetails); 
                    } catch { }

                    MessageBox.Show(errorDetails, "Błąd migracji", MessageBoxButton.OK, MessageBoxImage.Error);
                    throw;
                }
            }

            var mainViewModel = AppHost.Services.GetRequiredService<MainViewModel>();
            var loginViewModel = AppHost.Services.GetRequiredService<LoginViewModel>();
            mainViewModel.NavigateTo(loginViewModel);

            var startupForm = AppHost.Services.GetRequiredService<MainWindow>();
            startupForm.Show();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Błąd krytyczny startu aplikacji: {ex.Message}", "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
        }

        base.OnStartup(e);
    }

    protected override async void OnExit(ExitEventArgs e)
    {
        await AppHost!.StopAsync();
        base.OnExit(e);
    }
}

