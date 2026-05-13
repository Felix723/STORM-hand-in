namespace Domain;

/// <summary>
/// Natural order of occurrence; Pending first, Started second, Finished last.
/// </summary>
public enum StatusCode : int
{
    Pending = 10,
    Started = 20,
    Finished = 30,
    None = 0
}