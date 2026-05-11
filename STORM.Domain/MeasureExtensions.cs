namespace Domain;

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
