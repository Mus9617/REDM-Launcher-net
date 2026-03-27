using Microsoft.UI.Xaml;
using RedMCommunityLauncher.Helpers;
using RedMCommunityLauncher.ViewModels;

namespace RedMCommunityLauncher.Views;

public sealed partial class SettingsWindow : Window
{
    public SettingsViewModel ViewModel { get; }

    public SettingsWindow()
    {
        InitializeComponent();

        ViewModel = App.GetService<SettingsViewModel>();
        RootGrid.DataContext = ViewModel;
        ViewModel.CloseRequested += OnCloseRequested;

        AppWindow.Title = "Ajustes";
        ExtendsContentIntoTitleBar = true;
        SetTitleBar(SettingsDragRegion);

        WindowHelper.CenterWindow(this, 760, 520);
        _ = ViewModel.InitializeAsync();
    }

    private async void BrowseExecutableButton_Click(object sender, RoutedEventArgs e)
    {
        await ViewModel.BrowseForExecutableAsync(this);
    }

    private void OnCloseRequested(object? sender, EventArgs e)
    {
        Close();
    }
}
