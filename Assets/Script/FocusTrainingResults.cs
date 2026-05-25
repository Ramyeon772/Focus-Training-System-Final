using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class FocusTrainingResultRecord
{
    public string playedAt;
    public string gameId;
    public string gameName;
    public int score;
    public float accuracy;
    public float averageReactionTime;
    public int successLevel;
}

[Serializable]
public class FocusTrainingResultList
{
    public List<FocusTrainingResultRecord> records = new List<FocusTrainingResultRecord>();
}

public static class FocusTrainingResults
{
    private const string SaveKey = "FocusTraining.Results.v1";

    public static void Save(FocusTrainingResultRecord record)
    {
        FocusTrainingResultList list = LoadList();
        record.playedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        list.records.Add(record);
        PlayerPrefs.SetString(SaveKey, JsonUtility.ToJson(list));
        PlayerPrefs.Save();
    }

    public static List<FocusTrainingResultRecord> Load()
    {
        return LoadList().records;
    }

    public static void Clear()
    {
        PlayerPrefs.DeleteKey(SaveKey);
        PlayerPrefs.Save();
    }

    private static FocusTrainingResultList LoadList()
    {
        string json = PlayerPrefs.GetString(SaveKey, string.Empty);
        if (string.IsNullOrWhiteSpace(json))
        {
            return new FocusTrainingResultList();
        }

        try
        {
            FocusTrainingResultList list = JsonUtility.FromJson<FocusTrainingResultList>(json);
            return list ?? new FocusTrainingResultList();
        }
        catch
        {
            return new FocusTrainingResultList();
        }
    }
}
