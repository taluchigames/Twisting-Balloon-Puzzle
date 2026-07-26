using UnityEngine;

namespace Core
{
    public class ArrowModel
    {
        public Vector2Int Coordinate { get; private set; }
        public ArrowDirection Direction { get; private set; }

        public ArrowModel(Vector2Int startCoordinate, ArrowDirection direction)
        {
            Coordinate = startCoordinate;
            Direction = direction;
        }

        // Ok hareket ettiğinde koordinatını güncelleyecek metod
        public void UpdateCoordinate(Vector2Int newCoordinate)
        {
            Coordinate = newCoordinate;
        }

        // Okun baktığı yöne göre bir sonraki hedeflenen koordinatı hesaplar
        public Vector2Int GetNextCoordinate()
        {
            return Direction switch
            {
                ArrowDirection.Up => new Vector2Int(Coordinate.x, Coordinate.y + 1),
                ArrowDirection.Down => new Vector2Int(Coordinate.x, Coordinate.y - 1),
                ArrowDirection.Right => new Vector2Int(Coordinate.x + 1, Coordinate.y),
                ArrowDirection.Left => new Vector2Int(Coordinate.x - 1, Coordinate.y),
                _ => Coordinate
            };
        }
    }
}