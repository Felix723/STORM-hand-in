using Domain.Interfaces;

namespace Domain.Implementations;

public record OperationDto : IOperation
{
    public required string WorkOrder { get; init; }
    public required OperationCode Process { get; init; }
    public required string Machine { get; init; }
    public required int Progress { get; init; }

    public string Status => Progress switch
    {
        > 0 and < 100 => "Started",
        >= 100        => "Finished",
        _             => "Pending"
    };

    public override string ToString() => WorkOrder + Process + Machine + Status + Progress;
}
