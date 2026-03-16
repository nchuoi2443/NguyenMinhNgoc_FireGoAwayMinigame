using UnityEngine;

public class Hydrant : Pipe
{
    [SerializeField] private Transform nonRotatePart;
    [SerializeField] private Transform rotatePart;

    public override bool CanRotate => true;
    public override float RotateStepDegrees => 90f;
    public override bool IsSource => true;

    void Awake()
    {
        SetSourceFlag(true);
    }

    void Reset()
    {
        SetSourceFlag(true);
    }

    void OnValidate()
    {
        SetSourceFlag(true);
        RefreshDirectionData();
    }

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
