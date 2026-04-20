namespace Domain.Interfaces;

public static class ProcessType
{
    public const string Setup = "Setup";
    public const string Running = "Running";
    public const string Teardown = "Teardown";

    public static readonly IReadOnlyList<string> Ordered = [Setup, Running, Teardown];
}
