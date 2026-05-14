namespace Domain.Interfaces;

/// <summary>
/// Represents a single sub-task of setting up or tearing down a process.
/// Guarentees that you can read the contents of the sub-task and wether is marked as done
/// </summary>
public interface ITodo
{
    public string Todo { get; set; } 
    public bool Marked { get; set; }
}