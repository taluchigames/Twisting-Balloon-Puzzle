using UnityEngine;
using System.Collections.Generic;

public class MoveArrowCommand : Command
{
    private readonly Arrow arrow;
    private readonly GridManager gridManager;

    public MoveArrowCommand(Arrow arrow, GridManager gridManager)
    {
        this.arrow = arrow;
        this.gridManager = gridManager;
    }

    public override void Execute()
    {
        if (arrow.CurrentCell == null) return;

        // Okun şu an kapladığı tüm hücreler
        List<Cell> currentOccupiedCells = arrow.GetOccupiedCells();

        int nextX = arrow.CurrentCell.X;
        int nextY = arrow.CurrentCell.Y;

        bool isEscaping = false;
        Cell targetFrontCell = arrow.CurrentCell;

        // Okun ilerleyebileceği en son noktayı buluyoruz
        while (true)
        {
            int stepX = nextX;
            int stepY = nextY;

            // MoveArrowCommand.cs içindeki döngüde yer alan yön kontrolü
            switch (arrow.HeadDirection)
            {
                case ArrowDirection.Up: stepY += 1; break;
                case ArrowDirection.Down: stepY -= 1; break;
                case ArrowDirection.Right: stepX += 1; break;
                case ArrowDirection.Left: stepX -= 1; break;
            }

            // 1. Sınır dışına çıkış kontrolü (Kaçış!)
            if (!gridManager.IsValidPosition(stepX, stepY))
            {
                isEscaping = true;
                break;
            }

            // 2. Başka bir objeye çarpma kontrolü
            Cell nextCell = gridManager.GetCell(stepX, stepY);

            // Eğer hedef hücre dolu ve bu doluluk *başka bir oka* aitse (kendi gövdesi hariç) dur!
            if (nextCell.CurrentObject != null && nextCell.CurrentObject != arrow)
            {
                // Dikkat: Okun kendi arkasındaki gövdesi de bu hücrelerde olabilir, 
                // ancak ileri doğru giderken kendi arkası zaten boşalacağı için 
                // başka bir nesneye çarptığını kesinleştirmeliyiz.
                bool isHittingOwnBody = currentOccupiedCells.Contains(nextCell);

                if (!isHittingOwnBody)
                {
                    break; // Başka bir oka çarptı, hareket durur!
                }
            }

            nextX = stepX;
            nextY = stepY;
            targetFrontCell = nextCell;
        }

        // Eğer hiç ilerleyemediyse (önü tamamen tıkalıysa) hareket etme
        if (targetFrontCell == arrow.CurrentCell && !isEscaping)
        {
            Debug.Log("Hareket engellendi: Önü başka bir ok tarafından kapalı!");
            return;
        }

        // Eski hücrelerin bağlantısını kes
        foreach (var cell in currentOccupiedCells)
        {
            if (cell.CurrentObject == arrow)
            {
                cell.ClearObject();
            }
        }

        // Yeni pozisyona göre ok gövdesini yeniden konumlandır
        // Yeni baş hücresini ayarlıyoruz, Arrow.GetOccupiedCells() otomatik olarak arkasını hesaplayacak
        arrow.SetCell(targetFrontCell);

        List<Cell> newOccupiedCells = arrow.GetOccupiedCells();
        foreach (var cell in newOccupiedCells)
        {
            cell.SetObject(arrow);
        }

        if (isEscaping)
        {
            arrow.Escape();
            Debug.Log("Uzun ok başarıyla dışarı kaçtı!");
        }
        else
        {
            Debug.Log("Ok ileri kaydı.");
        }
    }
}