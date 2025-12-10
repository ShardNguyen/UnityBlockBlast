using UnityEngine;
using UnityEngine.EventSystems;

public class GridSlot : MonoBehaviour, IDropHandler
{
    public void OnDrop(PointerEventData eventData)
    {
        if (transform.childCount == 0)
        {
            GameObject dropped = eventData.pointerDrag;
            Draggable draggable = dropped.GetComponent<Draggable>();
            SetGridToTile(draggable);
        }
    }

    private void SetGridToTile(Draggable draggable)
    {
        // Get tile object of the preview tile
        // Along with grid object from this grid slot
        TileObject tile = draggable.GetComponent<TileObject>();
        GridObject grid = this.GetComponent<GridObject>();

        if (!tile || !grid)
        {
            return;
        }

        // Set tile object with grid and vice versa
        grid.SetTile(tile);
        draggable.parentAfterDrag = this.transform;
    }
}
