using UnityEngine;

public class LevelLoader : MonoBehaviour
{
    [SerializeField] private ArrowFactory arrowFactory;
    [SerializeField] private LevelData currentLevelData;

    private void Start()
    {
        if (currentLevelData != null)
        {
            LoadLevel(currentLevelData);
        }
        else
        {
            Debug.LogError("Yüklenecek LevelData atanmadı!");
        }
    }

    public void LoadLevel(LevelData levelData)
    {
        foreach (var arrowData in levelData.arrows)
        {
            // arrowData.length YERİNE arrowData.pathNodes gönderiyoruz!
            ArrowView arrowView = arrowFactory.CreateArrow(arrowData.direction, arrowData.coordinate.x, arrowData.coordinate.y, arrowData.pathNodes);

            if (arrowView != null && LevelManager.Instance != null)
            {
                LevelManager.Instance.RegisterArrow(arrowView.Model);
            }
        }
        Debug.Log("Bölüm yüklendi. Kıvrımlı oklar aktif.");
    }
}