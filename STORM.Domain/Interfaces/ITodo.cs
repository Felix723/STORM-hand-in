namespace Domain.Interfaces;

public interface ITodo
{
    //string and bool + the way IOperation does it
    public string Todo { get;  }
    public bool Marked { get;  }
}