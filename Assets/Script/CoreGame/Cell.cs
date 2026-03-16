using UnityEngine;
using DG.Tweening;

public class Cell : MonoBehaviour
{
    public bool isOccupied = false;
    public bool isHaveWater = false;
    public Transform snapPoint; // Gán một Empty Object ở tâm của Cell vào đây
    [SerializeField] private bool snapToGridOnAwake = true;
    [SerializeField] private bool isFixedCell = false;
    [SerializeField] private GameObject occupantObject;
    [SerializeField] private bool[] waterDirections = new bool[4]; // Top, Right, Down, Left
    [SerializeField] private float rotateDuration = 0.2f;
    [SerializeField] private Ease rotateEase = Ease.OutCubic;
    [SerializeField] private float waterBounceHeight = 0.08f;
    [SerializeField] private float waterBounceDuration = 0.16f;
    [SerializeField] private float waterBounceInterval = 0.35f;
    [SerializeField] private Ease waterBounceEase = Ease.InOutSine;

    private GridManager gridManager;
    private DragableObject occupant;
    private Tween rotateTween;
    private Tween waterBounceTween;
    private bool isRotating;
    private Vector3 basePosition;

    public GameObject OccupantObject => occupantObject;
    public DragableObject Occupant => occupant;
    public bool IsFixedCell => isFixedCell;

    void Awake()
    {
        gridManager = FindFirstObjectByType<GridManager>();
        EnsureDirectionArray();
        if (snapPoint == null)
        {
            snapPoint = transform;
        }

        if (snapToGridOnAwake && gridManager != null)
        {
            transform.position = gridManager.GetSnapPosition(transform.position);
        }

        basePosition = transform.position;
    }

    public void RefreshOccupancyState()
    {
        ResolveOccupantReferences();

        if (occupantObject == null)
        {
            occupant = null;
            isOccupied = false;
            isHaveWater = false;
            ClearDirections();
            return;
        }

        isOccupied = true;
        SyncDirectionsFromPipe();
    }

    #region Cell N Grid Setup
    void OnValidate()
    {
        EnsureDirectionArray();
    }

    void OnMouseDown()
    {
        if (!Application.isPlaying)
        {
            return;
        }

        if (gridManager == null)
        {
            gridManager = FindFirstObjectByType<GridManager>();
        }

        gridManager?.NotifyCellPressed(this);
    }

    void OnMouseUp()
    {
        if (!Application.isPlaying)
        {
            return;
        }

        if (gridManager == null)
        {
            gridManager = FindFirstObjectByType<GridManager>();
        }

        gridManager?.NotifyCellReleased(this);
    }

    void OnMouseUpAsButton()
    {
        if (!Application.isPlaying)
        {
            return;
        }

        if (gridManager == null)
        {
            gridManager = FindFirstObjectByType<GridManager>();
        }

        gridManager?.NotifyCellClicked(this);

        ResolveOccupantReferences();

        if (occupant == null)
        {
            return;
        }

        Pipe pipe = occupantObject != null ? occupantObject.GetComponent<Pipe>() : null;
        if (isFixedCell || pipe == null || !pipe.CanRotate)
        {
            return;
        }

        RotateClockwise();
    }

    // Hàm thực hiện việc hít Pipe vào tâm ô
    public void SnapObject(DragableObject dragable)
    {
        if (dragable == null)
        {
            return;
        }

        Pipe pipe = dragable.GetComponent<Pipe>();
        if (pipe == null)
        {
            return;
        }

        if (occupant != null && occupant != dragable)
        {
            occupant.HandleRemovedFromCell(this);
        }

        Transform snapTarget = dragable.SnapParent != null ? dragable.SnapParent : dragable.transform;
        snapTarget.SetParent(transform, true);
        snapTarget.position = snapPoint != null ? snapPoint.position : transform.position;

        occupant = dragable;
        occupantObject = dragable.gameObject;
        isOccupied = true;
        dragable.HandleSnappedToCell(this);
        SyncDirectionsFromPipe();

        if (Application.isPlaying)
        {
            if (gridManager == null)
            {
                gridManager = FindFirstObjectByType<GridManager>();
            }

            gridManager?.RecalculateWaterFlow();
        }
    }

    public void Release()
    {
        if (occupant != null)
        {
            occupant.HandleRemovedFromCell(this);
        }

        occupant = null;
        occupantObject = null;
        isOccupied = false;
        isHaveWater = false;
        ClearDirections();
    }
    #endregion

    public bool CanFlowTo(int directionIndex)
    {
        if (waterDirections == null || directionIndex < 0 || directionIndex > 3)
        {
            return false;
        }

        return waterDirections[directionIndex];
    }

    public void RotateClockwise()
    {
        ResolveOccupantReferences();

        if (isFixedCell || isRotating || occupant == null)
        {
            return;
        }

        Pipe pipe = occupantObject != null ? occupantObject.GetComponent<Pipe>() : null;
        if (pipe == null || !pipe.CanRotate)
        {
            return;
        }

        if (Mathf.Approximately(pipe.RotateStepDegrees, 0f))
        {
            return;
        }

        isRotating = true;

        pipe.RotateClockwise();
        SyncDirectionsFromPipe();

        if (Application.isPlaying)
        {
            if (gridManager == null)
            {
                gridManager = FindFirstObjectByType<GridManager>();
            }

            gridManager?.RecalculateWaterFlow();
            gridManager?.NotifyCellRotated(this);
            GameEventBus.RuntimeInstance.PublishPipeRotated(new PipeRotatedEvent(this, pipe));
        }

        rotateTween?.Kill();
        rotateTween = pipe.PlayRotateTween(rotateDuration, rotateEase);
        if (rotateTween == null)
        {
            isRotating = false;
            return;
        }

        rotateTween
            .OnComplete(() =>
            {
                isRotating = false;
                rotateTween = null;
            })
            .OnKill(() =>
            {
                isRotating = false;
                rotateTween = null;
            });
    }

    void ResolveOccupantReferences()
    {
        if (occupant == null && occupantObject != null)
        {
            occupant = occupantObject.GetComponent<DragableObject>();
        }

        if (occupantObject == null && occupant != null)
        {
            occupantObject = occupant.gameObject;
        }

        if (occupant == null)
        {
            DragableObject candidate = GetComponentInChildren<DragableObject>(true);
            if (candidate != null && !candidate.IsCell)
            {
                occupant = candidate;
                occupantObject = candidate.gameObject;
                isOccupied = true;
            }
        }
    }

    void SyncDirectionsFromPipe()
    {
        EnsureDirectionArray();
        ClearDirections();

        if (occupantObject == null)
        {
            return;
        }

        Pipe pipe = occupantObject.GetComponent<Pipe>();
        if (pipe == null)
        {
            return;
        }

        pipe.AttachToCell(this);
        for (int i = 0; i < 4; i++)
        {
            waterDirections[i] = pipe.IsOpen((Pipe.PipeDirection)i);
        }
    }

    public void NotifyPipeDataChanged()
    {
        SyncDirectionsFromPipe();
        if (Application.isPlaying)
        {
            gridManager?.RecalculateWaterFlow();
        }
    }

    public void SetHaveWater(bool hasWater)
    {
        isHaveWater = hasWater;

        if (!Application.isPlaying)
        {
            return;
        }

        if (hasWater)
        {
            StartWaterBounce();
            return;
        }

        StopWaterBounce();
    }

    void StartWaterBounce()
    {
        if (waterBounceTween != null && waterBounceTween.IsActive())
        {
            return;
        }

        basePosition = transform.position;
        float height = Mathf.Max(0f, waterBounceHeight);
        float duration = Mathf.Max(0.01f, waterBounceDuration);
        float interval = Mathf.Max(0f, waterBounceInterval);

        Sequence sequence = DOTween.Sequence();
        sequence.Append(transform.DOMoveY(basePosition.y + height, duration).SetEase(waterBounceEase));
        sequence.Append(transform.DOMoveY(basePosition.y, duration).SetEase(waterBounceEase));
        if (interval > 0f)
        {
            sequence.AppendInterval(interval);
        }

        waterBounceTween = sequence.SetLoops(-1, LoopType.Restart);
    }

    void StopWaterBounce()
    {
        waterBounceTween?.Kill();
        waterBounceTween = null;
        transform.position = new Vector3(transform.position.x, basePosition.y, transform.position.z);
    }

    void ClearDirections()
    {
        EnsureDirectionArray();
        for (int i = 0; i < waterDirections.Length; i++)
        {
            waterDirections[i] = false;
        }
    }

    void EnsureDirectionArray()
    {
        if (waterDirections == null || waterDirections.Length != 4)
        {
            waterDirections = new bool[4];
        }
    }

    void OnDestroy()
    {
        rotateTween?.Kill();
        waterBounceTween?.Kill();
    }
}
