using System;
using Unity.VisualScripting;
using UnityEngine;

public class TestChunkGrid : MonoBehaviour
{
    [SerializeField] Board board;

    [SerializeField] GameObject chunk;
    [SerializeField] GameObject tile;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        chunk.transform.position = board.ChunkGrid2WorldPos(board.GetHoveredChunkGrid());
        tile.transform.position = board.TileGrid2WorldPos(board.GetHoveredTileGrid());
    }
}
