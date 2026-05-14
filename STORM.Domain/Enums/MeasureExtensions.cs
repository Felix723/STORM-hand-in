namespace Domain;

/// <summary>
/// A default fall back if the maximum capacity for a process is not available from a source of truth (i.e database or similar)
/// </summary>
public static class MeasureExtensions
{
    public static int DefaultMaximum(this Measure measure) => measure switch
    {
        Measure.Percent => 100,
        Measure.Piece   => 10,
        Measure.Meter   => 5000,
        _               => 100
    };
}
