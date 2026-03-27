using Microsoft.UI.Xaml;
using RedMCommunityLauncher.Helpers;
using RedMCommunityLauncher.Services;
using RedMCommunityLauncher.ViewModels;

namespace RedMCommunityLauncher.Views;

public sealed partial class MainWindow : Window
{
    public MainWindowViewModel ViewModel { get; }

    public MainWindow()
    {
        InitializeComponent();

        ViewModel = App.GetService<MainWindowViewModel>();
        RootGrid.DataContext = ViewModel;

        AppWindow.Title = LauncherInfo.CommunityName;
        ExtendsContentIntoTitleBar = true;
        SetTitleBar(DragRegion);

        App.GetService<IDialogService>().Initialize(this);
        WindowHelper.CenterWindow(this, 1280, 820);

        _ = ViewModel.InitializeAsync();
    }
}
