using UnityEngine;
using UnityEditor;
using System.IO;

public class LevelEditorWindow : EditorWindow
{
    private int gridWidth = 8;
    private int gridHeight = 8;
    private string levelName = "Level_New";

    private LevelData targetLevelData;

    [MenuItem("Tools/Puzzle Level Editor")]
    public static void ShowWindow()
    {
        GetWindow<LevelEditorWindow>("Puzzle Level Editor");
    }

    private void OnGUI()
    {
        GUILayout.Label("Level Tasarım Aracı", EditorStyles.boldLabel);
        
        EditorGUILayout.Space();
        targetLevelData = (LevelData)EditorGUILayout.ObjectField("Düzenlenecek Level", targetLevelData, typeof(LevelData), false);

        EditorGUILayout.Space();
        gridWidth = EditorGUILayout.IntField("Grid Genişliği", gridWidth);
        gridHeight = EditorGUILayout.IntField("Grid Yüksekliği", gridHeight);
        levelName = EditorGUILayout.TextField("Level Dosya Adı", levelName);

        EditorGUILayout.Space();
        if (GUILayout.Button("Yeni Level Data Oluştur", GUILayout.Height(30)))
        {
            CreateNewLevelData();
        }

        if (targetLevelData != null)
        {
            EditorGUILayout.Space();
            EditorGUILayout.HelpBox("Seçilen LevelData üzerinden Inspector ile okları ekleyebilir veya bu aracı genişletebilirsin.", MessageType.Info);
        }
    }

    private void CreateNewLevelData()
    {
        LevelData asset = ScriptableObject.CreateInstance<LevelData>();
        asset.width = gridWidth;
        asset.height = gridHeight;

        string dirPath = "Assets/Data/Levels";
        if (!Directory.Exists(dirPath))
        {
            Directory.CreateDirectory(dirPath);
        }

        string path = $"{dirPath}/{levelName}.asset";
        
        // Aynı isimde dosya varsa üzerine yazmayı önle
        path = AssetDatabase.GenerateUniqueAssetPath(path);

        AssetDatabase.CreateAsset(asset, path);
        AssetDatabase.SaveAssets();

        targetLevelData = asset;
        Selection.activeObject = asset;

        Debug.Log($"Yeni Level Data oluşturuldu: {path}");
    }
}