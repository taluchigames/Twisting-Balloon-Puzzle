using System;
using UnityEngine;

/// <summary>
/// Oyunun mantıksal Grid yapısını yöneten sınıf.
/// Bu sınıf yalnızca Grid bilgilerini tutar.
/// </summary>
public class GridManager : MonoBehaviour
{
    [Header("Grid Settings")]
    private Cell[,] cells;
    [SerializeField]
    [Min(1)]
    private int width = 8;

    [SerializeField]
    [Min(1)]
    private int height = 8;

    [SerializeField]
    [Min(0.1f)]
    private float cellSize = 1f;

    /// <summary>
    /// Grid genişliği.
    /// </summary>
    public int Width => width;

    /// <summary>
    /// Grid yüksekliği.
    /// </summary>
    public int Height => height;

    /// <summary>
    /// Bir hücrenin dünya üzerindeki boyutu.
    /// </summary>
    public float CellSize => cellSize;


    private void Awake()
    {
        ValidateGrid();
        CreateGrid();
    }

    /// <summary>
    /// Grid ayarlarının geçerli olduğundan emin olur.
    /// </summary>
    private void ValidateGrid()
    {
        if (width <= 0)
        {
            Debug.LogError("Grid Width 0'dan büyük olmalıdır.");
        }

        if (height <= 0)
        {
            Debug.LogError("Grid Height 0'dan büyük olmalıdır.");
        }

        if (cellSize <= 0)
        {
            Debug.LogError("Cell Size 0'dan büyük olmalıdır.");
        }
    }


    private void CreateGrid()
    {
        cells = new Cell[width, height];

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                cells[x, y] = new Cell(x, y);
            }
        }

        Debug.Log($"Grid oluşturuldu. Boyut: {width} x {height}");
    }
    public bool IsValidPosition(int x, int y)
    {
        return x >= 0 &&
               x < width &&
               y >= 0 &&
               y < height;
    }

    public Cell GetCell(int x, int y)
    {
        if (!IsValidPosition(x, y))
        {
            return null;
        }

        return cells[x, y];
    }
    public Vector3 GridToWorldPosition(int x, int y)
    {
        return new Vector3(
            x * cellSize,
            y * cellSize,
            0f);
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.white;

        for (int x = 0; x <= width; x++)
        {
            Vector3 start = new Vector3(x * cellSize, 0, 0);
            Vector3 end = new Vector3(x * cellSize, height * cellSize, 0);

            Gizmos.DrawLine(start, end);
        }

        for (int y = 0; y <= height; y++)
        {
            Vector3 start = new Vector3(0, y * cellSize, 0);
            Vector3 end = new Vector3(width * cellSize, y * cellSize, 0);

            Gizmos.DrawLine(start, end);
        }
    }
}