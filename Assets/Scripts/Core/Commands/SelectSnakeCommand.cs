/// <summary>
/// Bir Arrow'un seçilmesini temsil eder.
/// </summary>
public class SelectArrowCommand : Command
{
    private readonly Arrow arrow;

    public SelectArrowCommand(Arrow arrow)
    {
        this.arrow = arrow;
    }

    public override void Execute()
    {

    }
}