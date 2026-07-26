using UnityEngine;
using System.Collections.Generic;

public class MoveSnakeCommand : Command
{
    private readonly Snake snake;
    private readonly GridManager gridManager;

    public MoveSnakeCommand(Snake snake, GridManager gridManager)
    {
        this.snake = snake;
        this.gridManager = gridManager;
    }

    public override void Execute()
    {
        if (snake.CurrentCell == null)
            return;

        Cell currentHead = snake.CurrentCell;

        List<Cell> occupiedCells = snake.GetOccupiedCells();

        // Kendi gövdesini geçici olarak gridden kaldırıyoruz.
        foreach (Cell cell in occupiedCells)
        {
            if (cell.CurrentObject == snake)
                cell.ClearObject();
        }

        Vector2Int moveOffset = GetMoveOffset();

        Cell lastValidHead = currentHead;
        bool escaped = false;

        while (true)
        {
            int nextX = lastValidHead.X + moveOffset.x;
            int nextY = lastValidHead.Y + moveOffset.y;

            // Grid dışına çıktıysa kaçış
            if (!gridManager.IsValidPosition(nextX, nextY))
            {
                escaped = true;
                break;
            }

            Cell nextHead = gridManager.GetCell(nextX, nextY);

            if (!CanOccupy(nextHead))
                break;

            lastValidHead = nextHead;
        }

        // Hareket edemediyse eski halini geri yükle
        if (lastValidHead == currentHead && !escaped)
        {
            foreach (Cell cell in occupiedCells)
                cell.SetObject(snake);

            return;
        }

        snake.SetCell(lastValidHead);

        foreach (Cell cell in snake.GetOccupiedCells())
            cell.SetObject(snake);

        if (escaped)
        {
            snake.Escape();
        }
    }

    private Cell FindFinalHeadCell()
    {
        return null;
    }

    private Vector2Int GetMoveOffset()
    {
        return snake.Direction switch
        {
            MoveDirection.Up => Vector2Int.up,
            MoveDirection.Down => Vector2Int.down,
            MoveDirection.Left => Vector2Int.left,
            MoveDirection.Right => Vector2Int.right,
            _ => Vector2Int.zero
        };
    }

    private bool CanOccupy(Cell headCell)
    {
        var positions = snake.GetWorldPositions(headCell);

        foreach (var pos in positions)
        {
            if (!gridManager.IsValidPosition(pos.x, pos.y))
                return false;

            Cell cell = gridManager.GetCell(pos.x, pos.y);

            if (cell.CurrentObject != null && cell.CurrentObject != snake)
                return false;
        }

        return true;
    }
}