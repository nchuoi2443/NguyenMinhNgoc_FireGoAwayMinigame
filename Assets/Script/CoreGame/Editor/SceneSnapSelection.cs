#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

[InitializeOnLoad]
public static class SceneSnapSelection
{
    private static bool isUpdatingSelection;

    static SceneSnapSelection()
    {
        Selection.selectionChanged += HandleSelectionChanged;
    }

    private static void HandleSelectionChanged()
    {
        if (isUpdatingSelection || Application.isPlaying)
        {
            return;
        }

        GridManager gridManager = Object.FindFirstObjectByType<GridManager>();
        if (gridManager == null)
        {
            return;
        }

        Transform activeTransform = Selection.activeTransform;
        if (activeTransform == null)
        {
            gridManager.ClearActivePipe();
            return;
        }

        Cell cell = activeTransform.GetComponentInParent<Cell>();
        if (cell != null)
        {
            if (gridManager.TrySnapSelectedPipeToCell(cell))
            {
                DragableObject snappedPipe = gridManager.SelectedPipe;
                if (snappedPipe != null)
                {
                    isUpdatingSelection = true;
                    Selection.activeGameObject = snappedPipe.gameObject;
                    isUpdatingSelection = false;
                }
            }
            return;
        }

        DragableObject dragable = activeTransform.GetComponentInParent<DragableObject>();
        if (dragable != null)
        {
            if (dragable.IsCell)
            {
                gridManager.ClearActivePipe();
            }
            else
            {
                gridManager.SetActivePipe(dragable);
            }

            return;
        }

        gridManager.ClearActivePipe();
    }
}
#endif
