using UnityEngine;

public class BeltSystem : MonoBehaviour
{
    void OnCollisionStay2D(Collision2D collision)
    {
        float BeltForce = 10f;
        collision.rigidbody.AddForce(transform.right * BeltForce, 0);
    }
}
