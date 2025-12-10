using System.IO;
using UnityEngine;

public class DeathCounter : MonoBehaviour
{
    [System.Serializable]
    private class DeathData
    {
        public int counter = 0;
    }

    public GameConstants gameConstants;

    private string filePath;
    private DeathData data;

    void Awake()
    {
        filePath = Path.Combine(Application.persistentDataPath, "death_counter.json");

        if (File.Exists(filePath) == false)
        {
            // 파일 없으면 생성
            data = new DeathData { counter = 0 };
            SaveToFile();
        }
        else
        {
            // 파일 존재 → 불러오기
            string json = File.ReadAllText(filePath);
            data = JsonUtility.FromJson<DeathData>(json);

            if (data == null)
            {
                // 파일 깨져있으면 새로 생성
                data = new DeathData { counter = 0 };
                SaveToFile();
            }
        }
        Debug.Log($"DeathCounter Path: ${filePath}");

        // gameConstants와 동기화
        gameConstants.DeathCounter = data.counter;
    }
    public void OnDeath()
    {
        // 증가
        data.counter += 1;

        // 파일 업데이트
        SaveToFile();

        // 동기화
        gameConstants.DeathCounter = data.counter;
    }

    private void SaveToFile()
    {
        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(filePath, json);
    }
}
