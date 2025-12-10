using System.Collections.Generic;
using UnityEngine;
using Gameplay.Board;

namespace Gameplay.Block
{
    public class BlockObject : MonoBehaviour
    {
        public BoardObject ParentBoard { get; private set; }
        public Vector2Int CurrentPos { get; private set; }
        [SerializeField] public BlockSO blockSO;
        public List<TileObject> ActiveTiles { get; private set; }

        public void Setup(BoardObject parentBoard, BlockSO blockSO)
        {
            if (!blockSO || !parentBoard) return;

            this.blockSO = blockSO;
            this.ParentBoard = parentBoard;
            ActiveTiles = new List<TileObject>(blockSO.tilesPosition.Length);

            // // Spawn tiles for the active block
            // foreach (var blockPos in blockSO.tilesPosition)
            // {
            //     var newTile = ParentBoard.SpawnTile(blockSO.tileSO);
            //     ActiveTiles.Add(newTile);
            // }
        }

        public void MoveTo(Vector2Int pos)
        {
            int width = ParentBoard.Width;
            int height = ParentBoard.Height;
            
            // Check if every tiles in the block is valid
            for (var i = 0; i < blockSO.tilesPosition.Length; i++)
            {
                var activeTilesPos = blockSO.tilesPosition[i] + pos;
                if (activeTilesPos.x < 0 || activeTilesPos.x >= width || activeTilesPos.y < 0 || activeTilesPos.y >= height)
                {
                    return;
                }
            }

            // Checkpoint when every tiles is valid
            CurrentPos = pos;
        }
    }
}

