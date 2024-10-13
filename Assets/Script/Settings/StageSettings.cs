using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
using System;

[CreateAssetMenu(fileName = "StageSettings", menuName = "ScriptableObjects/StageSettings")]
public class StageSettings : ScriptableObject
{
    public List<StageData> datas;

    public StageFlagData flagDatas;

    public static StageSettings instance;
    public static StageSettings Instance
    {
        get
        {
            if (!instance)
            {
                instance = Resources.Load<StageSettings>(nameof(StageSettings));
            }

            return instance;
        }
    }

    //リストのIDからデータを検索する
    public StageData Get(int id)
    {
        return datas.Find(data => data.Id == id).GetCopy();
    }

    public StageFlagData GetFlag()
    {
        Debug.Log("flagDatas.IsClear.Count "+flagDatas.IsClear.Count);
        return flagDatas.GetCopy();
    }
}

[Serializable]
public class StageData
{
    //タイトル
    public string Title;
    //データID
    public int Id;
    // 説明文
    [TextArea] public string Description;
    //ステージに最大いくつのウェーブを設定するか
    public int WaveCount;
    public List<int> EnemiesPerWave;
    //ボスがいるか
    public bool IsBoss;


    public StageData GetCopy()
    {
        return (StageData)MemberwiseClone();
    }
}


[Serializable]
public class StageFlagData
{
    public int stageUnlock;
    public List<bool> IsClear;

    public StageFlagData GetCopy()
    {
        return (StageFlagData)MemberwiseClone();
    }
}

//TODO Jsonファイルで値の更新を行う