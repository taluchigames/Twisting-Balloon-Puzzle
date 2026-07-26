using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance { get; private set; }

    private int _activeArrowCount = 0;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    /// <summary>
    /// Sahnede yeni bir ok yaratıldığında çağrılır (Ok sayısını artırır).
    /// </summary>
    public void RegisterSnake(Snake snake)
    {
        _activeArrowCount++;
        arrow.OnEscaped += HandleArrowEscaped; // Ok kaçtığında haber ver
    }

    private void HandleArrowEscaped()
    {
        _activeArrowCount--;
        CheckWinCondition();
    }

    private void CheckWinCondition()
    {
        if (_activeArrowCount <= 0)
        {
            Debug.Log("TEBRİKLER! BÖLÜM TAMAMLANDI! (LEVEL COMPLETE)");
            // 14. Aşamadaki (UI) Bölüm sonu ekranını burada açacağız.
        }
    }
}