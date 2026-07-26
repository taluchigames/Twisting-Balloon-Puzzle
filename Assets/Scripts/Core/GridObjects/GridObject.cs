using UnityEngine;

/// <summary>
/// Grid üzerinde bulunabilen tüm oyun objelerinin temel sınıfıdır.
/// </summary>
public abstract class GridObject
{
    /// <summary>
    /// Objenin bulunduğu hücre.
    /// </summary>
    public Cell CurrentCell { get; private set; }

    /// <summary>
    /// Objeyi belirtilen hücreye yerleştirir.
    /// </summary>
    public void SetCell(Cell cell)
    {
        CurrentCell = cell;
    }
}