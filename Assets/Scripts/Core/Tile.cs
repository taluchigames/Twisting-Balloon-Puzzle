using UnityEngine;

namespace Core
{
    public class Tile
    {
        public Vector2Int Coordinate { get; private set; }
        public TileType Type { get; set; }
        
        // İleride buraya IGridObject veya Arrow referansı gelecek
        public bool HasArrow { get; set; } 

        public Tile(Vector2Int coordinate, TileType type = TileType.Empty)
        {
            Coordinate = coordinate;
            Type = type;
            HasArrow = false;
        }

        // Hücrenin içine girilebilir olup olmadığını kontrol eder
        public bool IsWalkable()
        {
            return Type != TileType.Obstacle && !HasArrow;
        }
    }
}