using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Data.Core;
using Avalonia.Data.Core.Plugins;
using System.Linq;
using Avalonia.Markup.Xaml;
using PackageTracker.ViewModels;
using PackageTracker.Views;
using MsBox.Avalonia;
using PackageTracker.Persistence;
using Avalonia.Platform.Storage;
using Avalonia.Controls;

namespace PackageTracker;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        ContentControl mainView = ApplicationLifetime is ClassicDesktopStyleApplicationLifetime ? new MainView() : new MobileView();
        MainViewModel mainViewModel = new(new(new TSVFileDataAccess()));
        mainView.DataContext = mainViewModel;
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            // Avoid duplicate validations from both Avalonia and the CommunityToolkit. 
            // More info: https://docs.avaloniaui.net/docs/guides/development-guides/data-validation#manage-validationplugins
            DisableAvaloniaDataAnnotationValidation();
            desktop.MainWindow = new MainWindow { Content = mainView };
            mainViewModel.topLevel = TopLevel.GetTopLevel(desktop.MainWindow);
            mainViewModel.ShowMessageBox += (s, e) =>
            {
                MessageBoxManager.GetMessageBoxStandard(e.Item1, e.Item2).ShowWindowDialogAsync(desktop.MainWindow);
            };
        }
        else if (ApplicationLifetime is ISingleViewApplicationLifetime singleViewPlatform)
        {
            singleViewPlatform.MainView = mainView;
            mainViewModel.topLevel = TopLevel.GetTopLevel(singleViewPlatform.MainView);
            mainViewModel.ShowMessageBox += (s, e) =>
            {
                MessageBoxManager.GetMessageBoxStandard(e.Item1, e.Item2).ShowAsPopupAsync(mainView);
            };
        }
        base.OnFrameworkInitializationCompleted();
    }

    private void DisableAvaloniaDataAnnotationValidation()
    {
        // Get an array of plugins to remove
        var dataValidationPluginsToRemove =
            BindingPlugins.DataValidators.OfType<DataAnnotationsValidationPlugin>().ToArray();

        // remove each entry found
        foreach (var plugin in dataValidationPluginsToRemove)
        {
            BindingPlugins.DataValidators.Remove(plugin);
        }
    }
}