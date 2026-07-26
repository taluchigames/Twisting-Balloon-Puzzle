/// <summary>
/// Grid üzerinde bulunan bir Arrow'u temsil eder.
/// </summary>
public class Arrow : GridObject
{
    /// <summary>
    /// Arrow'un baktığı yön.
    /// </summary>
    public ArrowDirection Direction { get; private set; }

    public Arrow(ArrowDirection direction)
    {
        Direction = direction;
    }
}