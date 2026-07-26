using UnityEngine;
public class Cell
{
    public int X { get; }
    public int Y { get; }

    public Vector2Int Position => new Vector2Int(X, Y);

    public GridObject CurrentObject { get; private set; }

    public Cell(int x, int y)
    {
        X = x;
        Y = y;
    }

    public void SetObject(GridObject gridObject)
    {
        CurrentObject = gridObject;

        if (gridObject != null)
        {
            gridObject.SetCell(this);
        }
    }
    public void ClearObject()
    {
        CurrentObject = null;
    }
}