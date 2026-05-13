namespace Domain
{
    ///<summary>
    /// Sorts process name strings by their ProcessCode enum value when recognized,
    /// falls back to alphabetical order for unknown process names.
    /// </summary>
    public class EnumNameComparer<T> : IComparer<string> where T : struct, Enum
    {
        public int Compare(string? x, string? y)
        {
            int rx = Rank(x), ry = Rank(y);
            return rx != ry ? rx.CompareTo(ry) : StringComparer.Ordinal.Compare(x, y);

            int Rank(string? s)
            {
                if (s is null) return int.MaxValue;
                foreach (var code in Enum.GetValues<T>())
                {
                    var value = Convert.ToInt32(code);
                    if (value == 0) continue;
                    if (s.Contains(code.ToString(), StringComparison.OrdinalIgnoreCase))
                        return value;
                }
                //else
                return int.MaxValue;
            }
        }
    }
}
