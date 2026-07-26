using UnityEngine;

namespace Core
{
    public class GridSystem
    {
        public int Width { get; private set; }
        public int Height { get; private set; }
        
        private readonly Tile[,] _tiles;

        public GridSystem(int width, int height)
        {
            Width = width;
            Height = height;
            _tiles = new Tile[width, height];

            InitializeGrid();
        }

        private void InitializeGrid()
        {
            for (int x = 0; x < Width; x++)
            {
                for (int y = 0; y < Height; y++)
                {
                    _tiles[x, y] = new Tile(new Vector2Int(x, y));
                }
            }
        }

        // Verilen koordinatın grid sınırları içinde olup olmadığını kontrol eder
        public bool IsValidCoordinate(Vector2Int coordinate)
        {
            return coordinate.x >= 0 && coordinate.x < Width &&
                   coordinate.y >= 0 && coordinate.y < Height;
        }

        // İstenilen koordinattaki Tile verisini döndürür
        public Tile GetTile(Vector2Int coordinate)
        {
            if (!IsValidCoordinate(coordinate))
            {
                Debug.LogWarning($"Geçersiz grid koordinatı istendi: {coordinate}");
                return null;
            }
            return _tiles[coordinate.x, coordinate.y];
        }
    }
}