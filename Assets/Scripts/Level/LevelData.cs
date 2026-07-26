using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "LevelData_", menuName = "Puzzle/Level Data", order = 1)]
public class LevelData : ScriptableObject
{
    public int width = 8;
    public int height = 8;

    public List<ArrowSpawnData> arrows = new List<ArrowSpawnData>();
}

[System.Serializable]
public struct ArrowSpawnData
{
    public ArrowDirection direction;
    public Vector2Int coordinate;

    // Artık int length kullanmıyoruz, onun yerine okun gövde düğümlerini tutuyoruz
    public List<Vector2Int> pathNodes;
}