/// <summary>
/// Komutları çalıştırmaktan sorumludur.
/// </summary>
public class CommandInvoker
{
    public void Execute(Command command)
    {
        command.Execute();
    }
}