using Infrastructure.Mock.Services;

namespace Desktop;

/// <summary>
/// Used only for XAML design-time previews. Not instantiated at runtime.
/// </summary>
public class DesignMainViewModel : Logic.MainViewModel
{
    public DesignMainViewModel() : base(new MockDatabaseService()) { }
}
