    using UnityEditor.Callbacks;
using UnityEngine;

public class Player : MonoBehaviour
{
    public JoyStick joystick;
    Rigidbody2D rb;
    Collider2D Collider_P;
    public Vector2 Direction;
    public float HP = 100f;
    public float SPEED = 5f;
    public float ATKRANGE = 30f;
    public float ATK = 20f;
    public float ATKSPEED = 0.5f;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        Collider_P = GetComponent<Collider2D>();
    }
    void FixedUpdate()
    {
        Direction = joystick.Direction;
        rb.linearVelocity = Direction * SPEED;
        return;
    }
    void LateUpdate()
    {
        if (Direction.x > 0)
        {
            transform.rotation = Quaternion.Euler(0, 0, 0);
        }
        else
        {
            transform.rotation = Quaternion.Euler(0, 180, 0);
        }
    }
    public void TakeDamage(float damage)
    {
        HP -= damage;
        if (HP <= 0)
        {
            Dead();
        }
    }
    void Dead()
    {
        Debug.Log("Dead");
        Destroy(gameObject);
    }
}
