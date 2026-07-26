using UnityEngine;

/// <summary>
/// Arrow oluşturma işlemlerinden sorumludur.
/// </summary>
public class ArrowFactory : MonoBehaviour
{
    [Header("References")]


    [SerializeField]
    private ArrowView arrowPrefab;

    [SerializeField]
    private GridManager gridManager;

    public ArrowView CreateArrow(ArrowDirection direction, int x, int y)
    {
        Cell cell = gridManager.GetCell(x, y);

        if (cell == null)
        {
            Debug.LogError($"Cell bulunamadı: ({x}, {y})");
            return null;
        }

        Arrow model = new Arrow(direction);

        cell.SetObject(model);

        Vector3 worldPosition = gridManager.GridToWorldPosition(x, y);

        ArrowView view = Instantiate(
            arrowPrefab,
            worldPosition,
            Quaternion.identity);

        view.Initialize(model);

        return view;
    }

}

