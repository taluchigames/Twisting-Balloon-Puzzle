using UnityEngine;

/// <summary>
/// Level yükleme işlemlerinden sorumludur.
/// Şimdilik test amaçlı sabit bir level oluşturur.
/// </summary>
public class LevelLoader : MonoBehaviour
{
    [SerializeField]
    private ArrowFactory arrowFactory;

    private void Start()
    {
        LoadTestLevel();
    }

    private void LoadTestLevel()
    {
        arrowFactory.CreateArrow(ArrowDirection.Right, 1, 1);

        arrowFactory.CreateArrow(ArrowDirection.Up, 3, 2);

        arrowFactory.CreateArrow(ArrowDirection.Left, 5, 5);

        arrowFactory.CreateArrow(ArrowDirection.Down, 6, 1);
    }
}