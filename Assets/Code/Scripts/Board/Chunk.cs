using UnityEngine;



public class Chunk : MonoBehaviour
{
    public Transform TileContainer { get; set; }
    public Transform PieceContainer { get; set; }

    public Vector2Int ChunkGridPos { get; set; }

#nullable enable
    public Tile? TileAt(Vector2Int grid_pos) {
        foreach (Transform tile_transform in TileContainer)
        {
            Tile tile = tile_transform.gameObject.GetComponent<Tile>();

            if (tile.GridPos == grid_pos) return tile;
        }

        return null;
    }
#nullable disable

    public Vector2Int WorldPos2LocalTileGrid(Vector2 world_pos) {
        Vector2 relative = world_pos - new Vector2(transform.position.x, transform.position.y);
        return new Vector2Int((int)Mathf.Round(relative.x), (int)Mathf.Round(relative.y));
    }

    public Vector2 LocalTileGrid2WorldPos(Vector2Int grid_pos) {
        return new Vector2(transform.position.x, transform.position.y) + grid_pos;
    }

    void Start()
    {
        
    }

    void Update()
    {
        
    }
}
