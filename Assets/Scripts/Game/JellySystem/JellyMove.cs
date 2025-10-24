using UnityEngine;

public class JellyMove : MonoBehaviour
{
    public float moveSpeed = 2f;
    public float rayDistance = 0.5f;
    private Rigidbody2D rb;
    public LayerMask RailLayer;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    /*void FixedUpdate()
    {
        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down, rayDistance, RailLayer);
        if (hit.collider != null && hit.collider.CompareTag("Rail"))
        {
            rb.linearVelocity = new Vector2(moveSpeed, rb.linearVelocityY);
        }
        else
        {
            return;
        }
    }*/
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawLine(transform.position, transform.position + Vector3.down * rayDistance);
    }
}
