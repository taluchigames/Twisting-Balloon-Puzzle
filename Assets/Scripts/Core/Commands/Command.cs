/// <summary>
/// Oyunda gerçekleştirilebilecek tüm komutların temel sınıfıdır.
/// </summary>
public abstract class Command
{
    /// <summary>
    /// Komutu çalıştırır.
    /// </summary>
    public abstract void Execute();
}