using System;
using Gameplay.Board;
using UnityEngine.Tilemaps;

namespace Gameplay.Controllers
{
    public static class GameplayEvents
    {
        public static Action<BoardObject> OnBoardUpdated;
        public static Action<GridObject> OnGridSet;
        public static Action<TileObject> OnTileUpdated;
        public static Action<TileObject> OnTilePlaced;
        public static Action<GridObject, TileObject> OnTileMinoAssigned;

        public static Action OnCheckBoard;
    }
}