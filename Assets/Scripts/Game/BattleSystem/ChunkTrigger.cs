using Unity.VisualScripting;
using UnityEngine;

public class ChunkTrigger : MonoBehaviour
{
    GroundSystem gs;
    public GameObject TargetChunk;
    void Awake()
    {
        gs = FindAnyObjectByType<GroundSystem>();
    }

    private void OnTriggerEnter2D(Collider2D collider2D)
    {
        if(collider2D.CompareTag("Player"))
        {
            gs.currentChunk = TargetChunk;
        }
    }
    private void OnTriggerExit2D(Collider2D collider2D)
    {
        if(collider2D.CompareTag("Player"))
        {
            if(gs.currentChunk == TargetChunk)
            {
                gs.currentChunk = null;
            }
        }
    }
}
