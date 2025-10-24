    using System.Collections;
using UnityEngine;

public class Monster : MonoBehaviour
{
    public GameObject[] Spawner;
    public GameObject Player;
    Rigidbody2D rb;
    Collider2D collider_M;
    SpriteRenderer spriter;
    private Coroutine AttackCoroutine;
    bool isLive = true;
    public float HP;
    public float ATK;
    public float SPEED;
    public float ATKRANGE;
    public float ATK_COOLDOWN;
    private bool isAttack = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        collider_M = GetComponent<Collider2D>();
    }
    void FixedUpdate()
    {
        if (!isLive)
            return;

        float distance = Vector2.Distance(Player.transform.position, transform.position);

        if (!isAttack)
        {
            if (distance > ATKRANGE)
            {
                Vector2 PlayerDir = (Player.transform.position - rb.transform.position).normalized;
                rb.MovePosition(rb.position + PlayerDir * SPEED * Time.fixedDeltaTime);
            }
            else
            {
                StartCoroutine(Attack());
            }
        }
    }
    void LateUpdate()
    {
        if (Player.transform.position.x < transform.position.x)
        {
            transform.rotation = Quaternion.Euler(0, 180, 0);
        }
        else
        {
            transform.rotation = Quaternion.Euler(0, 0, 0);
        }
    }
    private IEnumerator Attack()
    {
        isAttack = true;
        Debug.Log("공격 시작, 애니메이션 넣을 자리");
        yield return new WaitForSeconds(0.2f); // 실제 공격 주는 시간

        if (Player != null)
        {
            Player player = Player.GetComponent<Player>();
            if (player != null)
            {
                player.TakeDamage(ATK);
                Debug.Log("플레이어 피격, 플레이어 남은 체력 :" + player.HP);
            }
        }
        yield return new WaitForSeconds(ATK_COOLDOWN);
        isAttack = false;
    }
    public void TakeDamage(float damage)
    {
        HP -= damage;
        if (HP <= 0)
        {
            Dead();
        }
    }
    private void Dead()
    {
        isLive = false;
        Debug.Log("Monster Dead");
        Destroy(gameObject);
    }
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, ATKRANGE);
    }
}
