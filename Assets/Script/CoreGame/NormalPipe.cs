using UnityEngine;

public class NormalPipe : Pipe
{
    [SerializeField] private Transform rotateTarget;

    public override bool CanRotate => true;
    public override float RotateStepDegrees => 90f;

    public override void RotateClockwise()
    {
        RotateDirectionsClockwise(1);
    }

    public override Transform GetRotateTarget()
    {
        return rotateTarget != null ? rotateTarget : transform;
    }
}
