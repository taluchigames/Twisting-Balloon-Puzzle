using UnityEngine;
public class ArrowView : GridObjectView<Arrow>

{
    [SerializeField]
    private float spriteRotationOffset;
    private void UpdateRotation()
    {
        float rotation = Model.Direction switch
        {
            ArrowDirection.Up => 0f,
            ArrowDirection.Right => -90f,
            ArrowDirection.Down => 180f,
            ArrowDirection.Left => 90f,
            _ => 0f
        };

        transform.rotation = Quaternion.Euler(
    0f,
    0f,
    rotation + spriteRotationOffset);
    }
    public override void Initialize(Arrow model)
    {
        base.Initialize(model);

        UpdateRotation();
    }

}