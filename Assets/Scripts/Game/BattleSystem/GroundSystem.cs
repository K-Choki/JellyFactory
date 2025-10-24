using System.Collections.Generic;
using Unity.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.LowLevel;

public class GroundSystem : MonoBehaviour
{
    public List<GameObject> Chunk = new List<GameObject>();
    public Player player;
    public Transform Player;
    public GameObject currentChunk;
    public float CheckRadius;
    public const float ChunkSize = 16;
    private Dictionary<string, GameObject> SpawnChunkName = new();
    private Vector2Int LastPlayerChunk;
    
    public LayerMask ChunkMask;
    public void Awake()
    {
        player = FindFirstObjectByType<Player>();
    }
    public void Start()
    {
        
        ChunkGenerate(CheckPlayerChunk());
    }
    public void Update()
    {
        ChunkGenerate();
    }
    public void SpawnChunk(int A, int B) // 청크 생성함수
    {
        string ChunkName = $"{A},{B}";
        
        if (SpawnChunkName.ContainsKey(ChunkName))
        {
            return;
        }
        
        Vector3 NoChunkPosition = new() { x = A * ChunkSize, y = B * ChunkSize };
        int rand = Random.Range(0, Chunk.Count);
        GameObject newChunk = Instantiate(Chunk[rand], NoChunkPosition, Quaternion.identity);
        SpawnChunkName.Add(ChunkName, newChunk);
    }
    public void SpawnChunk(Vector2Int OVLSCP) // 청크 생성함수 오버로딩
    {
        SpawnChunk(OVLSCP.x, OVLSCP.y);
    }
    public Vector2Int CheckPlayerChunk() // 현재 플레이어가 위치한 청크 위치 찾는 함수
    {
        int chunkX = Mathf.RoundToInt(Player.position.x / ChunkSize);
        int chunkY = Mathf.RoundToInt(Player.position.y / ChunkSize);
        return new Vector2Int(chunkX, chunkY);
    }
    public void ChunkGenerate()
    {

        Vector2Int playerPosition = CheckPlayerChunk();
        if (LastPlayerChunk != playerPosition)
        {
            LastPlayerChunk = playerPosition;
            ChunkGenerate(playerPosition);
        }
    }
    public void ChunkGenerate(Vector2Int playerPosition)
    {
        for (int i = -3; i < 4; i++)
            {
                for (int j = -3; j < 4; j++)
                {
                    //Vector3 checkPosition = new Vector3((playerPosition.x + i) * ChunkSize , (playerPosition.y + j) * ChunkSize);
                    SpawnChunk(playerPosition.x + i, playerPosition.y + j);
                }
            }
    }
}