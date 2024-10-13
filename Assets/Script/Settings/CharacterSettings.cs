using NUnit.Framework.Interfaces;
using System;
using System.Collections.Generic;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;

[CreateAssetMenu(fileName = "CharacterSettings", menuName = "ScriptableObjects/CharacterSettings")]
public class CharacterSettings : ScriptableObject
{
    // キャラクターデータ
    public List<CharacterData> datas;

    public static CharacterSettings instance;

    public static CharacterSettings Instance
    {
        get
        {
            if (!instance)
            {
                instance = Resources.Load<CharacterSettings>(nameof(CharacterSettings));
            }

            return instance;
        }
    }

    //リストのIDからデータを検索する
    public CharacterData Get(int id)
    {
        return (CharacterData)datas.Find(data => data.Id == id).GetCopy();
    }

    //敵生成
    public EnemyController CreateEnemy(int id, GameManager gameManager, Vector3 position)
    {
        Debug.Log("キャラ生成");
        //ステータス取得
        CharacterData data = Instance.Get(id);
        //オブジェクト
        GameObject obj = Instantiate(data.Prefab, position, Quaternion.identity);

        //データセット
        EnemyController ctrl = obj.GetComponent<EnemyController>();
        ctrl.Init(gameManager, data);

        return ctrl;
    }
}
public enum Type
{
    Stay,
    Move
}

[Serializable]
public class CharacterData : BaseData
{

    public Type EnemyType;

    public GameObject Prefab;

    //アビリティID
    public List<int> DefaultAbilityIds;
    //使用可能アビリティID
    public List<int> UsableAbilityIds;

    public float Attack;

    public float Defense;

    public float MoveInterval;

    public float MoveDistance;

    public int Score;

    //もし倒された場合に入手できる経験値
    public int DropExp;

    public float AbilityTime;

    public GameObject DropItem;
}