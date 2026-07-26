using System;
using System.Collections.Generic;
using UnityEngine;

public class Snake : GridObject
{
    /// <summary>
    /// Snake'in başına göre lokal hücreleri.
    /// (0,0) her zaman baştır.
    /// </summary>
    public List<Vector2Int> LocalCells { get; }

    /// <summary>
    /// Snake'in hareket yönü.
    /// </summary>
    public MoveDirection Direction { get; private set; }

    public event Action OnEscaped;

    public Snake(MoveDirection direction, List<Vector2Int> localCells)
    {
        Direction = direction;
        LocalCells = localCells ?? new List<Vector2Int> { Vector2Int.zero };
    }

    public List<Cell> GetOccupiedCells()
    {
        List<Cell> cells = new();

        if (CurrentCell == null)
            return cells;

        foreach (var pos in GetWorldPositions(CurrentCell))
        {
            Cell cell = GridManager.Instance.GetCell(pos.x, pos.y);

            if (cell != null)
                cells.Add(cell);
        }

        return cells;
    }

    public List<Vector2Int> GetWorldPositions(Cell headCell)
    {
        List<Vector2Int> positions = new();

        foreach (var offset in LocalCells)
        {
            positions.Add(new Vector2Int(
                headCell.X + offset.x,
                headCell.Y + offset.y));
        }

        return positions;
    }
    public void SetDirection(MoveDirection direction)
    {
        Direction = direction;
    }

    public void Escape()
    {
        foreach (Cell cell in GetOccupiedCells())
        {
            if (cell.CurrentObject == this)
                cell.ClearObject();
        }

        OnEscaped?.Invoke();
    }

}