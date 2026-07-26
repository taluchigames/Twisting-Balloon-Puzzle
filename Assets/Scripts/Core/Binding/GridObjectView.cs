using UnityEngine;

/// <summary>
/// Grid üzerindeki tüm görsel objelerin temel sınıfıdır.
/// </summary>
public abstract class GridObjectView<T> : MonoBehaviour where T : GridObject
{
    public T Model { get; private set; }

    public virtual void Initialize(T model)
    {
        Model = model;
    }
}