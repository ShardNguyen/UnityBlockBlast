using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "BlockSO", menuName = "Scriptable Objects/BlockSO")]
public class BlockSO : ScriptableObject
{
    public TileSO tileSO;
    public Vector2Int[] tilesPosition;
}
