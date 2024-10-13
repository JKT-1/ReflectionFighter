using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.IO;
using System.Collections;


public class StageSelectManager : MonoBehaviour
{

    int stageSetId;
    string stageFlagFilePath;
    string playerDataFilePath;
    string playerDataSave = "PlayerData.json";
    string stageFlagSave = "StageFlagData.json";
    [SerializeField] private Button[] _stageButton;
    //public StageFlagData stageFlagDataInstance;
    public StageFlagData stageFlagData;
    public PlayerData playerData;

    private static StageSelectManager _instance;

    public static StageSelectManager Instance
    {
        get
        {
            if (_instance == null)
            {
                // シーン内に存在する StageManager を探す
                if (GameObject.Find("StageSelectManager"))
                {
                    _instance = GameObject.Find("StageSelectManager").GetComponent<StageSelectManager>();
                }
            }

            return _instance;
        }
    }
    private void Awake()
    {
        //ファイルパス取得
        stageFlagFilePath = Application.dataPath + "/" + stageFlagSave;
        playerDataFilePath = Application.dataPath + "/" + playerDataSave;
        SoundManager.Instance.PlayBGM(0);
        //stageFlagData = StageSettings.Instance.GetFlag();
        Debug.Log(stageFlagData.IsClear.Count);

    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // もしファイルがなかったらファイルを作成する
        if (!File.Exists(playerDataFilePath))
        {
            //キャラクター追加の場合は変更
            playerData = PlayerSettings.Instance.Get(100);
            Utils.JsonSave(playerData, playerDataFilePath);
            Debug.Log("StageDataJsonファイルがないので作成しました。");
        }
        else
        {
            //キャラクター追加の場合は(IDが一致しているものに応じて読み込む必要がある)
            playerData = Utils.JsonLoad<PlayerData>((playerDataFilePath));
            //キャラクターをもし追加するならIDの式自体を変更する必要がある
            Debug.Log("PlayerJsonファイルをロードしました。");
        }

        // もしファイルがなかったらファイルを作成する
        if (!File.Exists(stageFlagFilePath))
        {
            stageFlagData = StageSettings.Instance.GetFlag();
            Utils.JsonSave(stageFlagData, stageFlagFilePath);
            Debug.Log("StageDataJsonファイルがないので作成しました。");
        }
        else
        {
            stageFlagData = Utils.JsonLoad<StageFlagData>(stageFlagFilePath);
            Debug.Log("StageDataJsonファイルをロードしました。");
        }

        // ここでstageFlagDataの内容を確認
        Debug.Log("stageFlagData.IsClear.Count: " + stageFlagData.IsClear.Count);


        for (int i = 0; i < _stageButton.Length; i++)
        {
            if (i <= stageFlagData.stageUnlock)
            {
                _stageButton[i].gameObject.SetActive(true);
            }
            else
            {
                _stageButton[i].gameObject.SetActive(false);
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void StageSelect(int stage)
    {
        SceneManager.LoadScene("Stage1-"+stage);
    }

    public void LoadNextScene(string sceneName)
    {
        SoundManager.Instance.PlaySE(15);
        StartCoroutine(LoadSceneAsync("Stage1-" + sceneName));
    }

    //TODO 呼び出しが、シーン遷移のオブジェクトロードの前にされているため、なんとかする

    private IEnumerator LoadSceneAsync(string sceneName)
    {
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName);

        while (!asyncLoad.isDone)
        {
            yield return null;
        }

        OnSetStage(stageSetId);
    }

    public void OnSetStageId(int id)
    {
        stageSetId = id;
    }

    public void OnSetStage(int id)
    {
        StageManager.Instance.SetStageId(id);
    }
}


