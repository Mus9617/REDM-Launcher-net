using Microsoft.UI.Xaml;
using Windows.Storage.Pickers;
using WinRT.Interop;

namespace RedMCommunityLauncher.Services;

public sealed class FilePickerService : IFilePickerService
{
    private readonly ILogService _logService;

    public FilePickerService(ILogService logService)
    {
        _logService = logService;
    }

    public async Task<string?> PickRedmExecutableAsync(Window ownerWindow)
    {
        try
        {
            var picker = new FileOpenPicker();
            picker.FileTypeFilter.Add(".exe");
            picker.SuggestedStartLocation = PickerLocationId.ComputerFolder;
            picker.CommitButtonText = "Seleccionar RedM";

            InitializeWithWindow.Initialize(picker, WindowNative.GetWindowHandle(ownerWindow));

            var file = await picker.PickSingleFileAsync();
            return file?.Path;
        }
        catch (Exception exception)
        {
            await _logService.LogAsync("The RedM executable picker failed.", exception);
            return null;
        }
    }
}
