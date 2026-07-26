/// <summary>
/// Bir Arrow'un hareket ettirilmesini temsil eder.
/// </summary>
public class MoveArrowCommand : Command
{
    private readonly Arrow arrow;

    public MoveArrowCommand(Arrow arrow)
    {
        this.arrow = arrow;
    }

    public override void Execute()
    {

    }
}