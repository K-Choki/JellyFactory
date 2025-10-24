using System;
using UnityEngine;
using UnityEngine.Rendering;

public class JellyCreate : MonoBehaviour
{
    [Header("젤리 생성 관련")]
    public GameObject[] jelly; // 젤리 업글시 다음 젤리로 넘어가기위한, 젤리 배열
    public Transform spawnPoint; // 젤리 스폰 포인트
    [Header("젤리 생성 속도 관련")]
    public float JellyCreateTimer = 5; // 젤리 스폰되는 시간
    public float JCT_Decrease; // 젤리 스폰 감소 시간
    public float JCT_RealTime; // 젤리 실제 스폰시간
    [Header("젤리 업그레이드 관련")]
    public int JellyLevel = 0;
    public int JellyUpgradeCost = 1000;
    public int JellyCreateSpeedCost = 100;
    public float CostIncreaseRatio = 3f;
    void Awake()
    {
        JellyLevel = GameManager.gamemanager.Game_JellyLevel;
        JCT_Decrease = GameManager.gamemanager.Game_JCT_Decrease;
    }
    void Start()
    {
        UpgradeSpawnTimer();
        StartSpawn();
    }
    void JellySpawn()
    {
        int index = Mathf.Clamp(JellyLevel, 0, jelly.Length - 1);
        GameObject newJelly = Instantiate(jelly[index], spawnPoint.position, Quaternion.identity);

        JellySell jellysell = newJelly.GetComponent<JellySell>();
        if (jellysell != null)
        {
            jellysell.jellyLevel = JellyLevel;
        }
    }
    public void Jelly_DecreaseUpgrade() // 생성 속도 업그레이드
    {
        float maxDecrease = 4.5f;
        if (JCT_Decrease >= maxDecrease)
        {
            Debug.Log("젤리 생성 시간 최대레벨 달성");
            return;
        }
        if (GameManager.gamemanager.Game_Money > JellyCreateSpeedCost)
        {
            GameManager.gamemanager.DecreaseMoney(JellyCreateSpeedCost);
            Debug.Log("젤리 생성 시간 업그레이드");
            ChangeSpawnDecrease(0.5f);
            GameManager.gamemanager.Game_JCT_Decrease = JCT_Decrease;
            JellyCreateSpeedCost = Mathf.RoundToInt(JellyCreateSpeedCost * CostIncreaseRatio);
        }
        else
        {
            return;
        }
    }
    public void Jelly_PrefabsUpgrade()
    {
        if (JellyLevel >= jelly.Length - 1)
        {
            Debug.Log("최대 레벨을 이미 달성하였습니다.");
            return;
        }
        if (GameManager.gamemanager.Game_Money > JellyUpgradeCost)
        {
            GameManager.gamemanager.DecreaseMoney(JellyUpgradeCost);
            Debug.Log("젤리 업그레이드");
            JellyUpgradeCost = Mathf.RoundToInt(JellyUpgradeCost * CostIncreaseRatio);
        }
        else
        {
            return;
        }

        JellyLevel++;
        GameManager.gamemanager.Game_JellyLevel = JellyLevel;
        JellyUpgradeCost = Mathf.RoundToInt(JellyUpgradeCost * CostIncreaseRatio);
        Debug.Log("현재 젤리 레벨 : " + JellyLevel + ", 다음 업그레이드 비용 : " + JellyUpgradeCost);
    }
    public void AdminMoneyUp()
    {
        GameManager.gamemanager.AddMoney(10000000);
    }
    private void ChangeSpawnDecrease(float value)
    {
        JCT_Decrease += value;
        UpgradeSpawnTimer();
        StartSpawn();
        Debug.Log("새로운 생성간격 : " + JCT_RealTime);
    }
    private void UpgradeSpawnTimer()
    {
        JCT_RealTime = Mathf.Max(0.5f, JellyCreateTimer - JCT_Decrease);
    }
    private void StartSpawn()
    {
        CancelInvoke(nameof(JellySpawn));
        InvokeRepeating(nameof(JellySpawn), 1f, JCT_RealTime);
    }
}
