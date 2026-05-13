namespace Domain.Interfaces;

public interface IFilterOption
{
    /// <summary> Describes what toggling this filter options includes</summary>
    string Title { get; }
    /// <summary>Parent/Child structure to fit the sidebar view</summary>
    List<IFilterOption> Children { get; }
    /// <summary> Three state checkbox.</summary>
    bool? Selected { get; set; }
    /// <summary>Determines how the parent should update based on the state of the children. Three state: all selected, partial, none</summary>
    void UpdateStateFromChildren();
}