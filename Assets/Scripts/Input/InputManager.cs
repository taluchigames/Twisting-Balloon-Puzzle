using UnityEngine;
using UnityEngine.InputSystem; // Yeni Input sistemi kütüphanesi

public class InputManager : MonoBehaviour
{
    [SerializeField] private Camera mainCamera;
    [SerializeField] private GridManager gridManager;

    private void Awake()
    {
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }
    }

    private void Update()
    {
        // Pointer.current, hem fare sol tıkını hem de mobildeki tek parmak dokunuşunu aynı anda temsil eder.
        if (Pointer.current != null && Pointer.current.press.wasPressedThisFrame)
        {
            // Dokunulan veya tıklanan ekran koordinatını al
            Vector2 inputPosition = Pointer.current.position.ReadValue();
            HandleInput(inputPosition);
        }
    }

    private void HandleInput(Vector2 screenPosition)
    {
        Vector3 worldPosition = mainCamera.ScreenToWorldPoint(new Vector3(screenPosition.x, screenPosition.y, mainCamera.nearClipPlane));
        Vector2 touchPos2D = new Vector2(worldPosition.x, worldPosition.y);

        RaycastHit2D hit = Physics2D.Raycast(touchPos2D, Vector2.zero);

        if (hit.collider != null)
        {
            if (hit.collider.TryGetComponent(out ArrowView arrowView))
            {
                Arrow clickedArrowModel = arrowView.Model;

                // Komutu oluştur ve çalıştır
                MoveArrowCommand moveCmd = new MoveArrowCommand(clickedArrowModel, gridManager);
                moveCmd.Execute(); // İleride bunu CommandInvoker üzerinden çağıracağız
            }
        }
    }
}