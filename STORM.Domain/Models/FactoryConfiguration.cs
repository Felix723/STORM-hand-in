namespace Domain;

public static class FactoryConfiguration
{
    public static readonly IReadOnlyDictionary<string, Measure> MeasureByFactory = new Dictionary<string, Measure>
    {
        { "KAL", Measure.Meter },
        { "GLR", Measure.Piece },
    };
}
