using UnityEngine;

public class FixedPipe : Pipe
{
    [SerializeField] private Transform rotateTarget;

    public override bool CanRotate => false;
    public override float RotateStepDegrees => 0f;

    public override void RotateClockwise()
    {
    }

    public override Transform GetRotateTarget()
    {
        return rotateTarget != null ? rotateTarget : transform;
    }
}
