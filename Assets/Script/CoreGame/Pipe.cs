using UnityEngine;
using System.Collections.Generic;
using DG.Tweening;

public abstract class Pipe : MonoBehaviour
{
    public enum PipeDirection { Top = 0, Right = 1, Down = 2, Left = 3 }

    [System.Serializable]
    public class DirectionState
    {
        public PipeDirection direction;
        public bool isOpen;
    }

    [SerializeField] private bool ignoreRaycastInPlayMode = true;
    [SerializeField] private bool isSource = false;
    [SerializeField] private GameObject waterFx;
    [SerializeField] private List<DirectionState> openDirections = new()
    {
        new DirectionState { direction = PipeDirection.Top, isOpen = false },
        new DirectionState { direction = PipeDirection.Right, isOpen = false },
        new DirectionState { direction = PipeDirection.Down, isOpen = false },
        new DirectionState { direction = PipeDirection.Left, isOpen = false },
    };

    private readonly Dictionary<PipeDirection, bool> openDirectionMap = new();
    private Cell attachedCell;

    public abstract bool CanRotate { get; }
    public abstract float RotateStepDegrees { get; }
    public virtual bool IsSource => isSource;
    public virtual bool IsHouse => false;
    public bool HasWater { get; private set; }

    void Start()
    {
        if (Application.isPlaying && ignoreRaycastInPlayMode)
        {
            SetLayerRecursively(transform, LayerMask.NameToLayer("Ignore Raycast"));
        }
    }

    void OnValidate()
    {
        RefreshDirectionData();
    }

    public void AttachToCell(Cell cell)
    {
        attachedCell = cell;
    }

    public abstract void RotateClockwise();

    public abstract Transform GetRotateTarget();

    public Tween PlayRotateTween(float duration, Ease ease)
    {
        if (!CanRotate || Mathf.Approximately(RotateStepDegrees, 0f))
        {
            return null;
        }

        Transform rotateTarget = GetRotateTarget();
        if (rotateTarget == null)
        {
            return null;
        }

        return rotateTarget
            .DORotate(rotateTarget.eulerAngles + new Vector3(0f, RotateStepDegrees, 0f), duration, RotateMode.FastBeyond360)
            .SetEase(ease);
    }

    public void RotateFromInspectorButton()
    {
        float step = Mathf.Approximately(RotateStepDegrees, 0f) ? 90f : RotateStepDegrees;
        int quarterSteps = Mathf.RoundToInt(Mathf.Abs(step) / 90f);
        if (quarterSteps <= 0)
        {
            quarterSteps = 1;
        }

        RotateDirectionsClockwise(quarterSteps);

        Transform rotateTarget = GetRotateTarget();
        if (rotateTarget != null)
        {
            rotateTarget.Rotate(0f, step, 0f, Space.World);
        }

        if (attachedCell != null)
        {
            attachedCell.NotifyPipeDataChanged();
        }
    }



    protected void RotateDirectionsClockwise(int quarterSteps)
    {
        if (quarterSteps <= 0)
        {
            return;
        }

        EnsureDirectionEntries();
        RebuildDirectionMap();

        quarterSteps %= 4;
        for (int step = 0; step < quarterSteps; step++)
        {
            bool oldTop = IsOpen(PipeDirection.Top);
            bool oldRight = IsOpen(PipeDirection.Right);
            bool oldDown = IsOpen(PipeDirection.Down);
            bool oldLeft = IsOpen(PipeDirection.Left);

            SetDirection(PipeDirection.Top, oldLeft);
            SetDirection(PipeDirection.Right, oldTop);
            SetDirection(PipeDirection.Down, oldRight);
            SetDirection(PipeDirection.Left, oldDown);
        }
    }

    public bool IsOpen(PipeDirection direction)
    {
        if (openDirectionMap.Count == 0)
        {
            EnsureDirectionEntries();
            RebuildDirectionMap();
        }

        return openDirectionMap.TryGetValue(direction, out bool v) && v;
    }

    public void SetWaterState(bool hasWater)
    {
        HasWater = hasWater;
        if (waterFx != null) waterFx.SetActive(hasWater);
    }

    protected void SetSourceFlag(bool value)
    {
        isSource = value;
    }

    protected void RefreshDirectionData()
    {
        EnsureDirectionEntries();
        RebuildDirectionMap();
    }

    void EnsureDirectionEntries()
    {
        if (openDirections == null) openDirections = new List<DirectionState>();
        foreach (PipeDirection dir in System.Enum.GetValues(typeof(PipeDirection)))
        {
            if (!openDirections.Exists(e => e.direction == dir))
                openDirections.Add(new DirectionState { direction = dir, isOpen = false });
        }
    }

    void RebuildDirectionMap()
    {
        openDirectionMap.Clear();
        foreach (var e in openDirections)
            if (!openDirectionMap.ContainsKey(e.direction))
                openDirectionMap.Add(e.direction, e.isOpen);
    }

    void SetDirection(PipeDirection direction, bool isOpen)
    {
        openDirectionMap[direction] = isOpen;
        var entry = openDirections.Find(i => i.direction == direction);
        if (entry != null) entry.isOpen = isOpen;
    }

    void SetLayerRecursively(Transform root, int layer)
    {
        if (root == null || layer < 0) return;
        root.gameObject.layer = layer;
        for (int i = 0; i < root.childCount; i++)
            SetLayerRecursively(root.GetChild(i), layer);
    }
}
