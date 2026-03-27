using Microsoft.UI.Xaml;

namespace RedMCommunityLauncher.Services;

public interface IFilePickerService
{
    Task<string?> PickRedmExecutableAsync(Window ownerWindow);
}
