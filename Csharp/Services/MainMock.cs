using Csharp.Interfaces;

namespace Csharp.Services;

public class MainMock : IMainService
{
    private string _fetchedAppNameIdk { get; set; } = "Progress Manager";

    public string GetAppName()
    {
        return _fetchedAppNameIdk;
    }
    
}