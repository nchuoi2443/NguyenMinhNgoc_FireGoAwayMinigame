using UnityEngine;

[ExecuteAlways]
public class DragableObject : MonoBehaviour
{
    [SerializeField] private bool isCell = false;
    [SerializeField] private bool snapCellToGridInEditor = true;
    [SerializeField] private Transform snapParent;

    private GridManager gridManager;
    private Cell currentCell;

    public bool IsCell => isCell;
    public Cell CurrentCell => currentCell;
    public Transform SnapParent => snapParent != null ? snapParent : transform;

    void OnEnable()
    {
        TryResolveGridManager();
        TrySnapCellToGrid();
    }

    void OnValidate()
    {
        if (snapParent == null)
        {
            snapParent = transform;
        }

        TryResolveGridManager();
        TrySnapCellToGrid();
    }

    void Update()
    {
        TrySnapCellToGrid();
    }

    public void HandleRemovedFromCell(Cell sourceCell)
    {
        if (currentCell == sourceCell)
        {
            currentCell = null;
        }
    }

    public void HandleSnappedToCell(Cell targetCell)
    {
        currentCell = targetCell;
    }

    void TryResolveGridManager()
    {
        if (gridManager == null)
        {
            gridManager = FindFirstObjectByType<GridManager>();
        }
    }

    void TrySnapCellToGrid()
    {
        if (Application.isPlaying || !isCell || !snapCellToGridInEditor)
        {
            return;
        }

        TryResolveGridManager();
        if (gridManager == null)
        {
            return;
        }

        gridManager.SnapTransformToGrid(SnapParent);
    }
}
