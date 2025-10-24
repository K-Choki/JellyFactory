using UnityEngine;

public class JellySell : MonoBehaviour
{
    public int JellyPrice = 10; // 젤리 판매 금액
    public float JellyIncreaseRatio = 1.5f;
    private int _JellyLevel;
    private int sellPrice;

    public int jellyLevel
    {
        get { return _JellyLevel; }
        set
        {
            _JellyLevel = value;
            sellPrice = Mathf.RoundToInt(Mathf.RoundToInt(JellyPrice * Mathf.Pow(JellyIncreaseRatio, _JellyLevel)));
            Debug.Log($"{gameObject.name} 판매 가격 : {sellPrice}원 (레벨 : {_JellyLevel})");
        }
    }
        private void OnTriggerEnter2D(Collider2D cl)
    {
        if (cl.CompareTag("SellHole"))
        {
            GameManager.gamemanager.AddMoney(sellPrice);
            Debug.Log($"{gameObject.name} 판매완료! + {sellPrice}원");
            
            Destroy(gameObject);
        }
    }
}