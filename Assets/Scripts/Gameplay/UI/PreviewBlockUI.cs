using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Gameplay.UI
{
    public class PreviewBlockUI : MonoBehaviour, IBeginDragHandler, IEndDragHandler
    {
        [SerializeField] private Transform _boardUI;
        Vector2 beforeDragPos; // Needed when the block needs to return to its position
        Vector3 beforeDragScale;

        public void OnBeginDrag(PointerEventData eventData)
        {
            beforeDragPos = this.transform.position;
            beforeDragScale = this.transform.localScale;
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            // Check if cursor is out of the board range
            Vector2 mousePosition = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());

            GridLayoutGroup boardGrid = _boardUI.GetComponentInChildren<GridLayoutGroup>();
            var topLeftNode = boardGrid.transform.GetChild(0);
        }
    }
}

