using Gameplay.Controllers;
using UnityEngine;
using UnityEngine.UI;

public class TileObject : MonoBehaviour
{
    [SerializeField] public Image image;
    public GridObject CurrentGrid { get; private set; }
    public TileSO TileSO { get; private set; }

    private void OnEnable()
    {
        GameplayEvents.OnGridSet += SetGrid;
    }

    private void OnDisable()
    {
        GameplayEvents.OnGridSet -= SetGrid;
    }

    public void Setup(TileSO tileSO)
    {
        if (tileSO == null) return;

        this.TileSO = tileSO;
    }

    public void SetGrid(GridObject grid)
    {
        if (!grid)
        {
            Destroy(this.gameObject);
            return;
        }

        if (grid.hasTile) return;

        CurrentGrid = grid;
        GameplayEvents.OnTilePlaced?.Invoke(this);
    }
}
