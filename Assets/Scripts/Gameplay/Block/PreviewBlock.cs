using UnityEngine;
using UnityEngine.EventSystems;
using Gameplay.Board;
using UnityEngine.UI;
using UnityEngine.InputSystem;

namespace Gameplay.Block
{
    public class PreviewBlock : MonoBehaviour
    {
        [SerializeField] private TileObject _previewTilePrefab;
        [SerializeField] private Transform _tileContainer;
        [SerializeField] public BlockSO blockSO;

        public void Setup(BlockSO blockSO)
        {
            // Get one coordinate for drawing purposes
            Vector2Int basePos = blockSO.tilesPosition[0];

            // Instantiate the preview tiles
            for (int i = 0; i < blockSO.tilesPosition.Length; i++)
            {
                TileObject newTile = Instantiate(_previewTilePrefab, _tileContainer);
                newTile.image.sprite = blockSO.tileSO.tileSprite;

                // Calculate position to draw tile
                float width = _previewTilePrefab.GetComponent<RectTransform>().rect.width;
                float height = _previewTilePrefab.GetComponent<RectTransform>().rect.height;
                Vector2Int pos = blockSO.tilesPosition[i] - basePos;

                var newX = newTile.transform.localPosition.x + width * pos.x;
                var newY = newTile.transform.localPosition.y - height * pos.y;

                newTile.transform.localPosition = new Vector3(newX, newY, newTile.transform.localPosition.z);
            }
        }

        private void OnEnable()
        {
            Setup(this.blockSO);
        }
    }
}
