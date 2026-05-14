namespace Domain;

/// <summary>
/// If an operation code is known, it can be ordered and displayed following this enum.
/// Extend it when more operation codes become known.
/// </summary>
public enum OperationCode : int
{
    None = 0,
    Setup = 10,
    Running = 20,
    Teardown = 30 
}