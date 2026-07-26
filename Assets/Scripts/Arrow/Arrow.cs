using System;
using System.Collections.Generic;
using UnityEngine;

public class Arrow : GridObject
{
    // Okun başından kuyruğuna doğru kapladığı göreceli (relative) veya lokal koordinat noktaları
    // Örn: (0,0), (0,-1), (1,-1) -> L şeklinde bir ok
    public List<Vector2Int> PathNodes { get; private set; }
    
    // Okun başının baktığı çıkış yönü
    public ArrowDirection HeadDirection { get; private set; }

    public event Action OnEscaped;

    public Arrow(ArrowDirection headDirection, List<Vector2Int> pathNodes)
    {
        HeadDirection = headDirection;
        PathNodes = pathNodes ?? new List<Vector2Int>();
    }

    /// <summary>
    /// Okun şu an grid üzerinde kapladığı tüm dünya/grid hücrelerini döndürür.
    /// </summary>
    public List<Cell> GetOccupiedCells()
    {
        List<Cell> cells = new List<Cell>();
        if (CurrentCell == null || GridManager.Instance == null) return cells;

        int headX = CurrentCell.X;
        int headY = CurrentCell.Y;

        foreach (var node in PathNodes)
        {
            // Head (0,0) noktasına göre diğer gövde parçalarının grid koordinatı
            int targetX = headX + node.x;
            int targetY = headY + node.y;

            Cell cell = GridManager.Instance.GetCell(targetX, targetY);
            if (cell != null)
            {
                cells.Add(cell);
            }
        }

        return cells;
    }

    public void Escape()
    {
        foreach (var cell in GetOccupiedCells())
        {
            if (cell.CurrentObject == this)
            {
                cell.ClearObject();
            }
        }
        OnEscaped?.Invoke();
    }
}