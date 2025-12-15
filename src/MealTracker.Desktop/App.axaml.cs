using System;
using System.Linq;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Data.Core;
using Avalonia.Data.Core.Plugins;
using Avalonia.Markup.Xaml;
using MealTracker.Core.Data;
using MealTracker.Core.Data.Repositories;
using MealTracker.Desktop.ViewModels;
using MealTracker.Desktop.Views;
using Microsoft.Extensions.DependencyInjection;

namespace MealTracker.Desktop;

public partial class App : Application
{
    private static IServiceProvider? _serviceProvider;

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        // Configure services
        var services = new ServiceCollection();
        ConfigureServices(services);
        _serviceProvider = services.BuildServiceProvider();

        // Initialize database synchronously to ensure it's ready before ViewModels load
        var connectionString = DatabaseConfig.GetConnectionString();
        var initializer = new DatabaseInitializer(connectionString);
        initializer.InitializeAsync().GetAwaiter().GetResult();

        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            DisableAvaloniaDataAnnotationValidation();
            desktop.MainWindow = new MainWindow
            {
                DataContext = GetService<MainWindowViewModel>(),
            };
        }

        base.OnFrameworkInitializationCompleted();
    }

    private static void ConfigureServices(IServiceCollection services)
    {
        var connectionString = DatabaseConfig.GetConnectionString();

        // Repositories (Singleton - stateless)
        services.AddSingleton<IFoodSearchRepository>(new FoodSearchRepository(connectionString));
        services.AddSingleton<IMacroGoalRepository>(new MacroGoalRepository(connectionString));
        services.AddSingleton<IMealEntryRepository>(new MealEntryRepository(connectionString));
        services.AddSingleton<IDailyLogRepository>(sp =>
            new DailyLogRepository(
                connectionString,
                sp.GetRequiredService<IMacroGoalRepository>(),
                sp.GetRequiredService<IMealEntryRepository>()));

        // ViewModels (Transient - per-view instance)
        services.AddTransient<MainWindowViewModel>();
        services.AddTransient<DailyLogViewModel>();
        services.AddTransient<GoalsViewModel>();
        services.AddTransient<FoodSearchViewModel>();
    }

    public static T GetService<T>() where T : class
    {
        if (_serviceProvider is null)
            throw new InvalidOperationException("Service provider not initialized");

        return _serviceProvider.GetRequiredService<T>();
    }

    private void DisableAvaloniaDataAnnotationValidation()
    {
        var dataValidationPluginsToRemove =
            BindingPlugins.DataValidators.OfType<DataAnnotationsValidationPlugin>().ToArray();

        foreach (var plugin in dataValidationPluginsToRemove)
        {
            BindingPlugins.DataValidators.Remove(plugin);
        }
    }
}