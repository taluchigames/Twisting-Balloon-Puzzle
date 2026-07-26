using System; // Action kullanabilmek için eklendi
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
    /// Obje her yeni bir hücreye yerleştiğinde tetiklenecek olay (Event).
    /// </summary>
    public event Action<Cell> OnCellChanged;

    /// <summary>
    /// Objeyi belirtilen hücreye yerleştirir.
    /// </summary>
    public void SetCell(Cell cell)
    {
        CurrentCell = cell;
        
        // Eğer bu olayı dinleyen (abone olan) bir View varsa, ona yeni hücreyi haber ver
        OnCellChanged?.Invoke(CurrentCell);
    }
}