using UnityEngine;
using System.Collections.Generic; // Liste yapısı için gereken kütüphane
public class SnakeFactory : MonoBehaviour
{
    [SerializeField] private SnakeView snakePrefab;

    public SnakeView CreateSnake(MoveDirection direction, int x, int y, List<Vector2Int> pathNodes = null)
    {
        Cell cell = GridManager.Instance.GetCell(x, y);
        if (cell == null) return null;

        // Eğer pathNodes boş gelirse, okun en azından kendi başı (0,0) olsun
        if (pathNodes == null || pathNodes.Count == 0)
        {
            pathNodes = new List<Vector2Int> { Vector2Int.zero };
        }

        // Yeni modele uygun yaratım
        Snake snakeModel = new Snake(direction, pathNodes);
        
        snakeModel.SetCell(cell); 
        foreach (var c in snakeModel.GetOccupiedCells())
        {
            c.SetObject(snakeModel);
        }

        SnakeView snakeView = Instantiate(snakePrefab);
        SnakeView.Initialize(SnakeModel);

        return snakeView;
    }
}