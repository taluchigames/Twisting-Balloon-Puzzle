using UnityEngine;
using System.Collections;
using System.Collections.Generic;

[RequireComponent(typeof(LineRenderer))]
[RequireComponent(typeof(EdgeCollider2D))] // Çizgiye tam oturan tıklama kutusu için şart!
public class ArrowView : GridObjectView<Arrow>
{
    private LineRenderer lineRenderer;
    private EdgeCollider2D edgeCollider;
    
    [Header("Görsel Ayarlar")]
    [SerializeField] private float lineWidth = 0.2f;

    public override void Initialize(Arrow model)
    {
        base.Initialize(model);

        lineRenderer = GetComponent<LineRenderer>();
        edgeCollider = GetComponent<EdgeCollider2D>();
        
        ConfigureComponents();
        DrawPath();

        transform.rotation = Quaternion.identity;

        Model.OnEscaped += HandleEscaped;
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
        if (Model != null)
        {
            Model.OnEscaped -= HandleEscaped;
        }
    }

    private void ConfigureComponents()
    {
        lineRenderer.startWidth = lineWidth;
        lineRenderer.endWidth = lineWidth;
        lineRenderer.useWorldSpace = false;
        lineRenderer.numCapVertices = 0;
        lineRenderer.numCornerVertices = 0;

        // Tıklama hassasiyeti için collider kalınlığı
        edgeCollider.edgeRadius = lineWidth / 2f; 
    }

    public void DrawPath()
    {
        if (Model == null || Model.CurrentCell == null) return;

        Vector3 cellWorldPos = GridManager.Instance.GridToWorldPosition(Model.CurrentCell.X, Model.CurrentCell.Y);
        transform.position = cellWorldPos;

        lineRenderer.positionCount = Model.PathNodes.Count;

        // Çizgi noktalarını diziye aktarıyoruz
        Vector3[] linePositions = new Vector3[Model.PathNodes.Count];
        // Collider için 2D vektör listesi hazırlıyoruz
        Vector2[] colliderPoints = new Vector2[Model.PathNodes.Count];

        for (int i = 0; i < Model.PathNodes.Count; i++)
        {
            float posX = Model.PathNodes[i].x;
            float posY = Model.PathNodes[i].y;

            Vector3 localPos = new Vector3(posX, posY, -0.1f);
            linePositions[i] = localPos;
            
            // Tıklama alanını çizgi ile birebir aynı konuma getiriyoruz
            colliderPoints[i] = new Vector2(posX, posY);
        }

        lineRenderer.SetPositions(linePositions);
        
        // EdgeCollider'a kıvrımlı rotayı tanıtıyoruz
        if (colliderPoints.Length > 1)
        {
            edgeCollider.points = colliderPoints;
        }
    }

    private void HandleEscaped()
    {
        StartCoroutine(YilanEscapeAnimation());
    }

    private IEnumerator YilanEscapeAnimation()
    {
        float speed = 15f;

        // Kaçış sırasında collider'ı kapatıyoruz ki başka oklarla çarpışma/engel yaratmasın
        if (edgeCollider != null) edgeCollider.enabled = false;

        lineRenderer.useWorldSpace = true;

        List<Vector3> currentPoints = new List<Vector3>();
        for (int i = 0; i < lineRenderer.positionCount; i++)
        {
            currentPoints.Add(lineRenderer.GetPosition(i) + transform.position);
        }

        Vector3 forwardDir = Model.HeadDirection switch
        {
            ArrowDirection.Up => Vector3.up,
            ArrowDirection.Down => Vector3.down,
            ArrowDirection.Right => Vector3.right,
            ArrowDirection.Left => Vector3.left,
            _ => Vector3.up
        };

        float timer = 0f;
        while (timer < 1.5f)
        {
            timer += Time.deltaTime;
            
            currentPoints[0] += forwardDir * (speed * Time.deltaTime);

            for (int i = 1; i < currentPoints.Count; i++)
            {
                currentPoints[i] = Vector3.MoveTowards(currentPoints[i], currentPoints[i - 1], speed * Time.deltaTime);
            }

            for (int i = 0; i < currentPoints.Count; i++)
            {
                lineRenderer.SetPosition(i, currentPoints[i]);
            }

            yield return null;
        }

        Destroy(gameObject);
    }
}