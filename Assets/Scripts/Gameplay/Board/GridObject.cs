using System;
using Gameplay.Controllers;
using UnityEngine;
using UnityEngine.UI;

public class GridObject : MonoBehaviour
{
    public Image image;
    public int x;
    public int y;
    public TileObject CurrentTile { get; private set; }
    public bool hasTile => CurrentTile;

    private void OnEnable()
    {
        GameplayEvents.OnTilePlaced += OnPlaceTile;
    }

    private void OnDisable()
    {
        GameplayEvents.OnTilePlaced -= OnPlaceTile;
    }

    public void SetPosition(int x, int y)
    {
        this.x = x;
        this.y = y;
    }

    public void SetTile(TileObject tile)
    {
        if (!tile) return;

        CurrentTile = tile;
        CurrentTile.SetGrid(this);
        GameplayEvents.OnCheckBoard?.Invoke();
    }

    private void OnPlaceTile(TileObject tile)
    {
        if (CurrentTile == tile && tile.CurrentGrid != this)
        {
            CurrentTile = null;
        }
        else if (tile.CurrentGrid == this)
        {
            CurrentTile = tile;
        }
    }
}
