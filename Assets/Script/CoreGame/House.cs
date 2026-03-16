using UnityEngine;

public class House : Pipe
{
    [SerializeField] private Transform nonRotatePart;
    [SerializeField] private Transform rotatePart;

    public override bool CanRotate => true;
    public override float RotateStepDegrees => 90f;
    public override bool IsHouse => true;

    public override void RotateClockwise()
    {
        RotateDirectionsClockwise(1);
    }

    public override Transform GetRotateTarget()
    {
        if (rotatePart != null)
        {
            return rotatePart;
        }

        return transform;
    }
}
