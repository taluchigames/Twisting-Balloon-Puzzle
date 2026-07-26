using UnityEngine;
using System.Collections;

/// <summary>
/// Tüm görsel Grid objelerinin türediği temel sınıf.
/// </summary>
public abstract class GridObjectView<T> : MonoBehaviour where T : GridObject
{
    public T Model { get; private set; }

    /// <summary>
    /// Jenerik tip olan T üzerinden modeli alır. (Örn: Arrow için Arrow, diğerleri için kendi modeli)
    /// </summary>
    public virtual void Initialize(T model)
    {
        Model = model;

        Model.OnCellChanged += HandleCellChanged;

        if (Model.CurrentCell != null)
        {
            transform.position = GridManager.Instance.GridToWorldPosition(Model.CurrentCell.X, Model.CurrentCell.Y);
        }
    }

    protected virtual void OnDestroy()
    {
        if (Model != null)
        {
            Model.OnCellChanged -= HandleCellChanged;
        }
    }

    private void HandleCellChanged(Cell newCell)
    {
        Vector3 targetWorldPosition = GridManager.Instance.GridToWorldPosition(newCell.X, newCell.Y);
        
        StopAllCoroutines();
        StartCoroutine(MoveToPosition(targetWorldPosition));
    }

    private IEnumerator MoveToPosition(Vector3 targetPos)
    {
        float moveSpeed = 15f; 
        
        while (Vector3.Distance(transform.position, targetPos) > 0.01f)
        {
            transform.position = Vector3.MoveTowards(transform.position, targetPos, Time.deltaTime * moveSpeed);
            yield return null; 
        }
        
        transform.position = targetPos;
    }
}