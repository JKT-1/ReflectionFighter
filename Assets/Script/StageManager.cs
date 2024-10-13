using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using UnityEngine.UI;
using DG.Tweening;
using UnityEngine.SceneManagement;

public class StageManager : MonoBehaviour
{
    [HideInInspector]public StageData stageData;
    public WaveText waveText;
    [HideInInspector]public int stageId;
    public int sumExp; //ステージで獲得した経験値
    private static StageManager _instance;

    public static StageManager Instance
    {
        get
        {
            if (_instance == null)
            {
                // シーン内に存在する StageManager を探す
                if (GameObject.Find("StageManager"))
                {
                    _instance = GameObject.Find("StageManager").GetComponent<StageManager>();
                }
            }
            return _instance;
        }
    }

    private void Awake()
    {

    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //Debug.Log("sumExp　" + sumExp);
    }
    void LoadStage(int id)
    {
        Debug.Log("id" + id);
        Debug.Log(" StageSettings.Instance.Get(id).EnemiesPerWave.Count" + StageSettings.Instance.Get(id).EnemiesPerWave.Count);
        stageData = StageSettings.Instance.Get(id);
        Debug.Log("StageLoading");
        Debug.Log("stageData.EnemiesPerWave.Count"+stageData.EnemiesPerWave.Count);
    }
    public void ClearStage(Text clearText)
    {
        clearText.DOFade(1f, 1f).From(0f).SetEase(Ease.OutQuad);
    }

    public void ReturnMap(string mapName)
    {
        Utils.GoScene(mapName);
    }

    public void SetStageId(int id)
    {
        stageId = id;
        Debug.Log("stageId　" + stageId);
    }

    // シーンがロードされたときに実行するメソッドを登録
    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    // シーンロードイベントの解除
    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    // シーンがロードされたときに呼ばれるメソッド
    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // シーンがロードされた後にオブジェクトを探す
        Debug.Log(GameObject.Find("StageManager"));

        // ここで他のオブジェクトの設定を行う
        _instance = GameObject.Find("StageManager").GetComponent<StageManager>();
        if (_instance != null)
        {
            Debug.Log("StageManager found!");
        }
        //TODO 他シーンからの遷移で LoadStageが動作していない
        LoadStage(stageId);
        waveText = GameObject.Find("WaveText").GetComponent<WaveText>();
        waveText.Init();
    }
}
