using UnityEngine;
using System.IO;

[System.Serializable]
public class SaveDataParameters
{
    public int Money;
    public int JellyLevel;
    public float JCT_Decrease;
}
public static class JsonManager
{
    private static string path = Application.persistentDataPath + "/save.json";

    public static void Save(SaveDataParameters data) // JSON File Save
    {
        string JSON = JsonUtility.ToJson(data, true);
        File.WriteAllText(path, JSON);
        Debug.Log("Json파일 저장 완료" + path);
    }
    public static SaveDataParameters Load() // SaveLoad JSON File
    {
        if (!File.Exists(path))
        {
            Debug.Log("저장된 파일없음. 님 개망함 수고");
            return null;
        }
        string json = File.ReadAllText(path);
        SaveDataParameters data = JsonUtility.FromJson<SaveDataParameters>(json);
        return data;
    }

    public static string GetPath() // Check JSON Path
    {
        return path;
    }
}
