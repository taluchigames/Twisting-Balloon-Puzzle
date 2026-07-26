using System;
using UnityEngine;

/// <summary>
/// Oyunun mantıksal Grid yapısını yöneten sınıf.
/// Bu sınıf yalnızca Grid bilgilerini tutar.
/// </summary>
public class GridManager : MonoBehaviour
{
    public static GridManager Instance { get; private set; }

    [Header("Grid Settings")]
    private Cell[,] cells;

    [SerializeField]
    [Min(1)]
    private int width = 8;

    [SerializeField]
    [Min(1)]
    private int height = 8;

    [SerializeField]
    [Min(0.1f)]
    private float cellSize = 1f;

    /// <summary>
    /// Grid genişliği.
    /// </summary>
    public int Width => width;

    /// <summary>
    /// Grid yüksekliği.
    /// </summary>
    public int Height => height;

    /// <summary>
    /// Bir hücrenin dünya üzerindeki boyutu.
    /// </summary>
    public float CellSize => cellSize;


    private void Awake()
    {
        // Singleton Kurulumu
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        ValidateGrid();
        CreateGrid();
    }

    /// <summary>
    /// Grid ayarlarının geçerli olduğundan emin olur.
    /// </summary>
    private void ValidateGrid()
    {
        if (width <= 0)
        {
            Debug.LogError("Grid Width 0'dan büyük olmalıdır.");
        }

        if (height <= 0)
        {
            Debug.LogError("Grid Height 0'dan büyük olmalıdır.");
        }

        if (cellSize <= 0)
        {
            Debug.LogError("Cell Size 0'dan büyük olmalıdır.");
        }
    }


    private void CreateGrid()
    {
        cells = new Cell[width, height];

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                cells[x, y] = new Cell(x, y);
            }
        }

        Debug.Log($"Grid oluşturuldu. Boyut: {width} x {height}");

        CenterCameraToGrid();
    }
    public bool IsValidPosition(int x, int y)
    {
        return x >= 0 &&
               x < width &&
               y >= 0 &&
               y < height;
    }

    public Cell GetCell(int x, int y)
    {
        if (!IsValidPosition(x, y))
        {
            return null;
        }

        return cells[x, y];
    }
    public Vector3 GridToWorldPosition(int x, int y)
    {
        return new Vector3(
            x * cellSize,
            y * cellSize,
            0f);
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.white;

        for (int x = 0; x <= width; x++)
        {
            Vector3 start = new Vector3(x * cellSize, 0, 0);
            Vector3 end = new Vector3(x * cellSize, height * cellSize, 0);

            Gizmos.DrawLine(start, end);
        }

        for (int y = 0; y <= height; y++)
        {
            Vector3 start = new Vector3(0, y * cellSize, 0);
            Vector3 end = new Vector3(width * cellSize, y * cellSize, 0);

            Gizmos.DrawLine(start, end);
        }
    }

    /// <summary>
    /// Kamerayı oluşturulan Grid'in tam merkezine ve boyutuna göre otomatik ayarlar.
    /// </summary>
    private void CenterCameraToGrid()
    {
        Camera mainCam = Camera.main;
        if (mainCam == null) return;

        // Grid'in merkez koordinatlarını bul (Genişliğin ve Yüksekliğin yarısı)
        float centerX = (width * cellSize) / 2f;
        float centerY = (height * cellSize) / 2f;

        // Kamerayı merkeze taşı (Z ekseni -10'da kalmalı ki sahneyi görebilsin)
        // Not: x ve y için yarım hücre (cellSize/2) ofseti çıkarıyoruz çünkü 
        // 0,0 noktası hücrenin merkezi değil, sol alt köşesidir.
        mainCam.transform.position = new Vector3(centerX, centerY, -10f);

        // Ekranın en ve boy oranına göre (Aspect Ratio) kameranın yakınlığını (Orthographic Size) ayarla
        float screenRatio = (float)Screen.width / Screen.height;
        float targetRatio = width / (float)height;

        float padding = 2f; // Kenarlarda ne kadar boşluk kalacağı (Unity birimi)

        if (screenRatio >= targetRatio)
        {
            // Ekran grid'den daha genişse, yüksekliğe göre hizala
            mainCam.orthographicSize = (height * cellSize / 2f) + padding;
        }
        else
        {
            // Ekran dar ise (Mobil cihazlar genellikle böyledir), genişliğe göre hizala
            float differenceInSize = targetRatio / screenRatio;
            mainCam.orthographicSize = (height * cellSize / 2f * differenceInSize) + padding;
        }

        Debug.Log("Kamera Grid merkezine hizalandı.");
    }
}