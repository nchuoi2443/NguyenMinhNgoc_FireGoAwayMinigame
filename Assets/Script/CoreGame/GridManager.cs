using UnityEngine;
using System.Collections.Generic;

[ExecuteAlways]
public class GridManager : MonoBehaviour
{
#region Grid SetUp
    [Header("Grid SetUp")]
    public int cols = 3;
    public int rows = 3;
    public float cellWidth = 1.2f;  // Khoảng cách giữa các ô theo trục X
    public float cellLength = 1.2f; // Khoảng cách giữa các ô theo trục Z
    [SerializeField] private Vector3 origin = Vector3.zero;
    [SerializeField] private Transform landSurface;
    [SerializeField] private bool autoSizeFromLand = true;
    [SerializeField] private bool snapCellsInEditMode = true;
    [SerializeField] private bool centerGridOnTransform = true;
    [SerializeField] private bool drawGridGizmos = true;
    [SerializeField] private Color gridColor = new Color(0f, 0.75f, 1f, 0.55f);
    [SerializeField] private float gridDepth = 0.05f;
    private DragableObject selectedPipe;
#endregion

#region CoreGame
    [Header("CoreGame")]
    private Cell[,] cellReferences;
    private Cell pressedCell;
    private Cell lastClickedCell;
    public event System.Action<GridManager> WaterFlowRecalculated;
    public event System.Action<Cell> CellRotated;

    public DragableObject SelectedPipe => selectedPipe;
    public Cell PressedCell => pressedCell;
    public Cell LastClickedCell => lastClickedCell;
    public bool IsLevelWon { get; private set; }
#endregion

#region Grid SetUp
    // Hàm này giúp tìm vị trí Snap gần nhất dựa trên tọa độ chuột/vật thể
    public Vector3 GetSnapPosition(Vector3 worldPos)
    {
        float width = Mathf.Max(cellWidth, 0.0001f);
        float length = Mathf.Max(cellLength, 0.0001f);

        // Tính toán chỉ số ô (index) dựa trên vị trí thế giới
        int x = Mathf.RoundToInt((worldPos.x - origin.x) / width);
        int y = Mathf.RoundToInt((worldPos.z - origin.z) / length);

        // Giới hạn trong phạm vi 3x3
        x = Mathf.Clamp(x, 0, cols - 1);
        y = Mathf.Clamp(y, 0, rows - 1);

        // Trả về tọa độ thực tế đã được hít vào lưới
        return new Vector3(origin.x + x * width, origin.y, origin.z + y * length);
    }

    public void SnapTransformToGrid(Transform target)
    {
        if (target == null)
        {
            return;
        }
        target.position = GetSnapPosition(target.position);
    }

    public void SetActivePipe(DragableObject pipe)
    {
        if (pipe != null && pipe.IsCell)
        {
            selectedPipe = null;
            return;
        }

        selectedPipe = pipe;
    }

    public void ClearActivePipe()
    {
        selectedPipe = null;
    }

    public bool TrySnapSelectedPipeToCell(Cell cell)
    {
        if (selectedPipe == null || cell == null)
        {
            return false;
        }

        SnapTransformToGrid(selectedPipe.SnapParent);
        cell.SnapObject(selectedPipe);
        CheckConnectionAroundCell(cell);
        return true;
    }

    void OnEnable()
    {
        RefreshGridLayout();
        RefreshCellReferences();
#if UNITY_EDITOR
        TrySnapCellsInEditor();
#endif
    }

    void Start()
    {
        if (!Application.isPlaying)
        {
            return;
        }

        RecalculateWaterFlow();
    }

    void OnValidate()
    {
        RefreshGridLayout();
        RefreshCellReferences();
#if UNITY_EDITOR
        TrySnapCellsInEditor();
#endif
    }

    void Update()
    {
        if (!Application.isPlaying)
        {
            RefreshGridLayout();
            RefreshCellReferences();
        }
    }

    void RefreshGridLayout()
    {
        UpdateGridFromLand();
        UpdateOriginFromTransform();
    }

#if UNITY_EDITOR
    [ContextMenu("Snap Cells To Grid (Editor Only)")]
    void ContextSnapCells()
    {
        if (Application.isPlaying)
        {
            return;
        }

        RefreshGridLayout();
        SnapChildCells();
    }

    void TrySnapCellsInEditor()
    {
        if (!snapCellsInEditMode || Application.isPlaying)
        {
            return;
        }

        RefreshGridLayout();
        SnapChildCells();
    }
#endif

    void SnapChildCells()
    {
        Cell[] cells = GetComponentsInChildren<Cell>(true);
        if (cells == null || cells.Length == 0)
        {
            cells = FindObjectsByType<Cell>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        }

        foreach (Cell cell in cells)
        {
            if (cell == null)
            {
                continue;
            }

            SnapTransformToGrid(cell.transform);
            if (cell.snapPoint == null)
            {
                cell.snapPoint = cell.transform;
            }
        }

        RefreshCellReferences();
    }

#endregion

#region CoreGame

    void RefreshCellReferences()
    {
        if (cols <= 0 || rows <= 0)
        {
            cellReferences = null;
            return;
        }

        if (cellReferences == null || cellReferences.GetLength(0) != cols || cellReferences.GetLength(1) != rows)
        {
            cellReferences = new Cell[cols, rows];
        }

        System.Array.Clear(cellReferences, 0, cellReferences.Length);

        Cell[] cells = GetComponentsInChildren<Cell>(true);
        if (cells == null || cells.Length == 0)
        {
            cells = FindObjectsByType<Cell>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        }

        foreach (Cell cell in cells)
        {
            if (cell == null)
            {
                continue;
            }

            cell.RefreshOccupancyState();

            Vector2Int index = WorldToGridIndex(cell.transform.position);
            if (!IsInsideGrid(index))
            {
                continue;
            }

            cellReferences[index.x, index.y] = cell;
        }
    }

    public bool CheckConnectionAroundCell(Cell centerCell)
    {
        if (centerCell == null)
        {
            return false;
        }

        RefreshCellReferences();
        Vector2Int centerIndex = WorldToGridIndex(centerCell.transform.position);
        if (!IsInsideGrid(centerIndex))
        {
            return false;
        }

        bool hasIncomingConnection = false;
        for (int dir = 0; dir < 4; dir++)
        {
            if (!centerCell.CanFlowTo(dir))
            {
                continue;
            }

            Vector2Int neighborIndex = centerIndex + DirectionToOffset(dir);
            if (!IsInsideGrid(neighborIndex))
            {
                continue;
            }

            Cell neighborCell = cellReferences[neighborIndex.x, neighborIndex.y];
            if (neighborCell == null || !neighborCell.isOccupied)
            {
                continue;
            }

            if (neighborCell.CanFlowTo(GetOppositeDirection(dir)))
            {
                hasIncomingConnection = true;
                break;
            }
        }

        return hasIncomingConnection;
    }

    public void NotifyCellPressed(Cell cell)
    {
        pressedCell = cell;
    }

    public void NotifyCellReleased(Cell cell)
    {
        if (pressedCell == cell)
        {
            pressedCell = null;
        }
    }

    public void NotifyCellClicked(Cell cell)
    {
        lastClickedCell = cell;
    }

    public void NotifyCellRotated(Cell cell)
    {
        CellRotated?.Invoke(cell);
    }

    Vector2Int WorldToGridIndex(Vector3 worldPos)
    {
        float width = Mathf.Max(cellWidth, 0.0001f);
        float length = Mathf.Max(cellLength, 0.0001f);
        int x = Mathf.RoundToInt((worldPos.x - origin.x) / width);
        int y = Mathf.RoundToInt((worldPos.z - origin.z) / length);
        return new Vector2Int(x, y);
    }

    bool IsInsideGrid(Vector2Int index)
    {
        return index.x >= 0 && index.x < cols && index.y >= 0 && index.y < rows;
    }

    Vector2Int DirectionToOffset(int direction)
    {
        switch (direction)
        {
            case 0: return new Vector2Int(0, 1);  // Top
            case 1: return new Vector2Int(1, 0);  // Right
            case 2: return new Vector2Int(0, -1); // Down
            case 3: return new Vector2Int(-1, 0); // Left
            default: return Vector2Int.zero;
        }
    }

    int GetOppositeDirection(int direction)
    {
        return (direction + 2) % 4;
    }

    public void RecalculateWaterFlow()
    {
        RefreshCellReferences();
        if (cellReferences == null) return;

        Queue<Vector2Int> q = new();
        bool[,] visited = new bool[cols, rows];

        for (int x = 0; x < cols; x++)
        {
            for (int y = 0; y < rows; y++)
            {
                Cell c = cellReferences[x, y];
                if (c != null)
                {
                    c.SetHaveWater(false);
                }

                Pipe p = GetPipe(c);
                if (p == null)
                {
                    continue;
                }

                p.SetWaterState(false);
                if (!c.isOccupied || !p.IsSource)
                {
                    continue;
                }

                visited[x, y] = true;
                p.SetWaterState(true);
                c.SetHaveWater(true);
                q.Enqueue(new Vector2Int(x, y));
            }
        }

        while (q.Count > 0)
        {
            Vector2Int idx = q.Dequeue();
            Cell current = cellReferences[idx.x, idx.y];
            if (current == null) continue;

            for (int dir = 0; dir < 4; dir++)
            {
                if (!current.CanFlowTo(dir)) continue;

                Vector2Int n = idx + DirectionToOffset(dir);
                if (!IsInsideGrid(n) || visited[n.x, n.y]) continue;

                Cell next = cellReferences[n.x, n.y];
                if (next == null || !next.isOccupied) continue;
                if (!next.CanFlowTo(GetOppositeDirection(dir))) continue;

                visited[n.x, n.y] = true;
                Pipe np = GetPipe(next);
                if (np != null) np.SetWaterState(true);
                next.SetHaveWater(true);
                q.Enqueue(n);
            }
        }

        bool wonNow = CheckWinCondition();
        if (wonNow && !IsLevelWon)
        {
            GameEventBus.RuntimeInstance.PublishLevelWon(new LevelWonEvent(this));
        }

        IsLevelWon = wonNow;
        WaterFlowRecalculated?.Invoke(this);
    }

    public bool CheckWinCondition()
    {
        bool hasSource = false;
        bool hasHouse = false;

        for (int x = 0; x < cols; x++)
        {
            for (int y = 0; y < rows; y++)
            {
                Pipe p = GetPipe(cellReferences[x, y]);
                if (p == null)
                {
                    continue;
                }

                if (p.IsSource)
                {
                    hasSource = true;
                }

                if (!p.IsHouse)
                {
                    continue;
                }

                hasHouse = true;
                if (!p.HasWater)
                {
                    return false;
                }
            }
        }

        return hasSource && hasHouse;
    }

    private Pipe GetPipe(Cell cell)
    {
        if (cell == null || !cell.isOccupied || cell.OccupantObject == null) return null;
        return cell.OccupantObject.GetComponent<Pipe>();
    }
#endregion

#region Grid SetUp

    void UpdateGridFromLand()
    {
        if (landSurface == null || cols <= 0 || rows <= 0)
        {
            return;
        }

        if (!TryGetLandBounds(out Bounds bounds))
        {
            return;
        }

        if (autoSizeFromLand)
        {
            if (bounds.size.x > 0f)
            {
                cellWidth = bounds.size.x;
            }

            if (bounds.size.z > 0f)
            {
                cellLength = bounds.size.z;
            }
        }
    }

    void UpdateOriginFromTransform()
    {
        if (!centerGridOnTransform)
        {
            return;
        }

        float width = Mathf.Max(cellWidth, 0.0001f);
        float length = Mathf.Max(cellLength, 0.0001f);
        Vector3 center = transform.position;
        Vector3 desiredOrigin = new Vector3(
            center.x - width * (cols - 1) * 0.5f,
            center.y,
            center.z - length * (rows - 1) * 0.5f);

        if (origin != desiredOrigin)
        {
            origin = desiredOrigin;
        }
    }

    bool TryGetLandBounds(out Bounds bounds)
    {
        bounds = default;
        if (landSurface == null)
        {
            return false;
        }

        Renderer[] renderers = landSurface.GetComponentsInChildren<Renderer>();
        if (renderers.Length > 0)
        {
            bounds = renderers[0].bounds;
            for (int i = 1; i < renderers.Length; i++)
            {
                bounds.Encapsulate(renderers[i].bounds);
            }

            return true;
        }

        Collider[] colliders = landSurface.GetComponentsInChildren<Collider>();
        if (colliders.Length > 0)
        {
            bounds = colliders[0].bounds;
            for (int i = 1; i < colliders.Length; i++)
            {
                bounds.Encapsulate(colliders[i].bounds);
            }

            return true;
        }

        bounds = new Bounds(landSurface.position, landSurface.lossyScale);
        return true;
    }
#endregion

#region Grid SetUp
#if UNITY_EDITOR
    void OnDrawGizmos()
    {
        if (!drawGridGizmos || cols <= 0 || rows <= 0 || cellWidth <= 0f || cellLength <= 0f)
        {
            return;
        }

        Gizmos.color = gridColor;
        float width = Mathf.Max(cellWidth, 0.0001f);
        float length = Mathf.Max(cellLength, 0.0001f);
        Vector3 gizmoSize = new Vector3(width, Mathf.Max(gridDepth, 0.001f), length);

        for (int x = 0; x < cols; x++)
        {
            for (int y = 0; y < rows; y++)
            {
                Vector3 cellCenter = new Vector3(origin.x + x * width, origin.y, origin.z + y * length);
                Gizmos.DrawWireCube(cellCenter, gizmoSize);
            }
        }
    }
#endif
#endregion
}
