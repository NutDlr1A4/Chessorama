using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI;



public class Chunk : MonoBehaviour
{
    [SerializeField] private Transform tile_container;
    public Transform TileContainer { get { return tile_container; } }

    [SerializeField] private Transform piece_container;
    public Transform PieceContainer { get { return piece_container; } }

    private List<Tile> tile_list = new();
    public List<Tile> TileList
    {
        get { return tile_list; }
    }

    public Vector2Int ChunkGridPos { get; set; }

    public Tile TileAt(Vector2Int grid_pos) {
        int index = grid_pos.y * 8 + grid_pos.x;
        return TileList[index];

        /*
        foreach (Transform tile_transform in TileContainer)
        {
            Tile tile = tile_transform.gameObject.GetComponent<Tile>();

            if (tile.GridPos == grid_pos) return tile;
        }

        return null;
        */
    }

    public Vector2Int WorldPos2LocalTileGrid(Vector2 world_pos) {
        Vector2 relative = world_pos - new Vector2(transform.position.x, transform.position.y);
        return new Vector2Int((int)Mathf.Round(relative.x), (int)Mathf.Round(relative.y));
    }

    public Vector2 LocalTileGrid2WorldPos(Vector2Int grid_pos) {
        return new Vector2(transform.position.x, transform.position.y) + grid_pos;
    }

    private void Awake()
    {
        tile_list = Enumerable.Repeat<Tile>(null, 64).ToList();
    }

    void Start()
    {
         
    }

    void Update()
    {
        
    }
}
