using UnityEngine;
using System.Collections.Generic; // Liste yapısı için gereken kütüphane

public class ArrowFactory : MonoBehaviour
{
    [SerializeField] private ArrowView arrowPrefab;

    public ArrowView CreateArrow(ArrowDirection direction, int x, int y, List<Vector2Int> pathNodes = null)
    {
        Cell cell = GridManager.Instance.GetCell(x, y);
        if (cell == null) return null;

        // Eğer pathNodes boş gelirse, okun en azından kendi başı (0,0) olsun
        if (pathNodes == null || pathNodes.Count == 0)
        {
            pathNodes = new List<Vector2Int> { Vector2Int.zero };
        }

        // Yeni modele uygun yaratım
        Arrow arrowModel = new Arrow(direction, pathNodes);
        
        arrowModel.SetCell(cell); 
        foreach (var c in arrowModel.GetOccupiedCells())
        {
            c.SetObject(arrowModel);
        }

        ArrowView arrowView = Instantiate(arrowPrefab);
        arrowView.Initialize(arrowModel);

        return arrowView;
    }
}