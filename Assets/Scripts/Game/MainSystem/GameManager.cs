using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager gamemanager;
    public Player player;
    public int Game_Money; // 현재 보유한 돈
    public int Game_JellyLevel; //젤리 레벨
    public float Game_JCT_Decrease; // 젤리 생성 시간 감소
    public Text moneyText; // Legacy Text
    private void Awake()
    {
        if (gamemanager == null)
        {
            gamemanager = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
        LoadGame();
    }
    private void Start()
    {
        UpdateMoneyUI();
    }

    private void UpdateMoneyUI()
    {
        if (moneyText != null)
        {
            moneyText.text = (Game_Money.ToString() + " Coin");
        }
    }
    public bool DecreaseMoney(int amount)
    {
        if (Game_Money >= amount)
        {
            Game_Money -= amount;
            Debug.Log("사용한 돈 : " + amount + ", 남은 돈 : " + Game_Money);
            UpdateMoneyUI();
            return true;
        }
        else
        {
            Debug.Log("돈이 부족합니다.");
            return false;       
        }
    }
    public void AddMoney(int amount)
    {
        Game_Money += amount;
        Debug.Log("돈 추가" + amount + "현재 돈 보유 : " + Game_Money);
        UpdateMoneyUI();
    }
    private void OnApplicationQuit()
    {
        SaveGame();
    }
    public void SaveGame()
    {
        SaveDataParameters data = new SaveDataParameters();
        data.Money = Game_Money;
        data.JellyLevel = Game_JellyLevel;
        data.JCT_Decrease = Game_JCT_Decrease;
        JsonManager.Save(data);
        Debug.Log("데이터 저장완료");
    }
    public void LoadGame()
    {
        SaveDataParameters data = JsonManager.Load();
        if (data != null)
        {
            Game_Money = data.Money;
            Game_JellyLevel = data.JellyLevel;
            Game_JCT_Decrease = data.JCT_Decrease;
            Debug.Log("데이터 불러옴");
            Debug.Log(Game_JCT_Decrease);
        }
        else
        {
            Game_Money = 0;
            Game_JellyLevel = 0;
            Game_JCT_Decrease = 0;

            Debug.Log("오류 : 불러올 데이터가 없음.");
            SaveGame();
        }
    }
}
