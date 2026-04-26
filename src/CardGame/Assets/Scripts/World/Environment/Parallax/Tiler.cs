using UnityEngine;

namespace MIDIFrogs.CardGame.Assets.Scripts.World.Environment.Parallax
{
    public class Tiler : MonoBehaviour
    {
        [Header("Source properties")]
        [SerializeField] private GameObject tilePrefab;
        [SerializeField] private Vector2 tileSize;

        [Header("Tile properties")]
        [SerializeField] private Vector2Int gridSize;
        [SerializeField] private Transform tilingRoot;

        private void Awake()
        {
            Vector2 initialLocation = tilingRoot.transform.position - (Vector3)(tileSize * gridSize / 2);
            initialLocation += tileSize * 0.5f;
            Vector2 location = initialLocation;
            for (int y = 0; y < gridSize.y; y++) 
            {
                for (int x = 0; x < gridSize.x; x++)
                {
                    Vector3 position = initialLocation + new Vector2(
                        x * tileSize.x,
                        y * tileSize.y);
                    position.z = tilingRoot.position.z;
                    Instantiate(tilePrefab, position, Quaternion.identity, tilingRoot);
                    location.x += tileSize.x;
                }
                location.x = initialLocation.x;
                location.y += tileSize.y;
            }
        }
    }
}
