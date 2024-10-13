using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class WaveManager : MonoBehaviour
{
    [SerializeField] StageManager stageManager;
    [SerializeField] WaveText waveText;
    [SerializeField] GameObject blockParent;
    [SerializeField] GameObject backGround;
    [SerializeField] BallController ballController;
    [SerializeField] BlockSpawnerController blockSpawnerController;
    [SerializeField] EnemySpawnerController enemySpawnerController;

    [SerializeField] GameObject cutInPanel;
    [SerializeField] GameObject redBlinkPanel;
    [SerializeField] GameObject parentDamageText;
    [SerializeField] Text bossText;
    [SerializeField] Text damageRateText;
    [SerializeField] Text clearText;
    [SerializeField] StageFlagData stageFlagData;
    [SerializeField] GameObject expUI;
    public GameObject backToMapButton;

    private int currentWave = 0;

    public float damageRate = 1;
    public int CurrentWave
    {
        get { return currentWave; }
    }

    private int defeatedEnemy = 0;

    string stageFlagFilePath;
    string stageFlagSave = "StageFlagData.json";

    private static WaveManager _instance;

    public static WaveManager Instance
    {
        get
        {
            if (_instance == null)
            {
                // GameManagerオブジェクトが存在しない場合、新しく作成する
                _instance = new GameObject("WaveManager").AddComponent<WaveManager>();
            }
            return _instance;
        }
    }
    private void Awake()
    {
        if (_instance == null)
        {
            _instance = this;
            //DontDestroyOnLoad(gameObject);
        }
        else if (_instance != this)
        {
            Destroy(gameObject);
        }
        stageFlagFilePath = Application.dataPath + "/" + stageFlagSave;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log(stageManager.stageId);
        stageFlagData = Utils.JsonLoad<StageFlagData>(stageFlagFilePath);
        StartWave();

        //Debug.Log("stageManager.stageData.EnemiesPerWave " + stageManager.stageData.EnemiesPerWave);
        //Debug.Log("stageManager.stageData.EnemiesPerWave.Count " + stageManager.stageData.EnemiesPerWave.Count);
        //Debug.Log("currentWave" + currentWave);
        //Debug.Log("defeatedEnemy " + defeatedEnemy);
        //Debug.Log("stageManager.stageData.EnemiesPerWave[currentWave] " + stageManager.stageData.EnemiesPerWave[currentWave]);
        //Debug.Log("stageManager.stageData.EnemiesPerWave.Count " + stageManager.stageData.EnemiesPerWave.Count);
        //Debug.Log("stageFlagData.IsClear.Count" + stageFlagData.IsClear.Count);
    }

    // Update is called once per frame
    void Update()
    {

        //Debug.Log(StageSelectManager.stageFlagData.IsClear);

        damageRateText.text = Utils.ConvertToPercentage(damageRate);

        
        //ウェーブごとの移行条件確認
        if (stageManager.stageData.EnemiesPerWave != null &&
            stageManager.stageData.EnemiesPerWave.Count > currentWave)
        {
            
            if (defeatedEnemy >= stageManager.stageData.EnemiesPerWave[currentWave] &&
                stageManager.stageData.EnemiesPerWave.Count <= stageManager.stageData.WaveCount)
            {
                // 一旦ボールは止める
                ballController.Rb2d.velocity = Vector2.zero;
                Utils.SetAlpha(ballController.gameObject.GetComponent<SpriteRenderer>().material, 0f);
                ballController.ballSet = true;

                // PanelTextDamageに子要素が何もないことを確認してから次のウェーブへ
                if (parentDamageText.transform.childCount == 0)
                {
                    NextWave();
                }
            }
        }
    }

    public void StartWave()
    {
        Debug.Log("初期化完了");
        currentWave = 0;
        damageRate = 1;
        if (currentWave + 1 == stageManager.stageData.WaveCount &&
            stageManager.stageData.IsBoss)
        {
            //ボス演出
            AdvanceBossWaveEffect();
            StartCoroutine(SoundManager.Instance.SwitchBGM(2));
        }
    }
    public void NextWave()
    {
        //ウェーブ更新
        currentWave++;

        //一回残りのブロックを消す
        for (int i =0; i<blockParent.transform.childCount;i++)
        {
            if (blockParent.transform != null)
            {
                Destroy(blockParent.transform.GetChild(i).gameObject);
            }
        }
        GameManager.Instance.ResetCharge();
        Time.timeScale = 0f;
        //ステージ移行アニメーション処理
        AdvanceWaveEffect();

        //条件分岐→まだWaveが残ってるなら次のWave、終わりならクリア
        if (currentWave >= stageManager.stageData.WaveCount)
        {
            ballController.ballSet = false;
            GameManager.Instance.player.SetEnabled(false);

            stageManager.ClearStage(clearText);
            Debug.Log(stageFlagData.IsClear);
            Debug.Log(stageFlagData.IsClear[stageManager.stageId]);
            if (stageFlagData.IsClear[stageManager.stageId] == false)
            {
                stageFlagData.stageUnlock++;
            }
            stageFlagData.IsClear[stageManager.stageId] = true;
            string fileName = "StageFlagData.json";
            string filePath = Application.dataPath + "/" + fileName;
            GameManager.Instance.player.Data.HP = GameManager.Instance.player.Data.MaxHP;
            Utils.JsonSave(stageFlagData,filePath);
            Debug.Log("After Save: " + (stageFlagData.IsClear[stageManager.stageId]));
            SoundManager.Instance.StopBGM();
            expUI.SetActive(true);
            SoundManager.Instance.PlaySE(8);
            GameManager.Instance.updateExp();
            //backToMapButton.SetActive(true);
            Debug.Log("ステージクリア！");

        }
        else
        {
            Debug.Log("Wave進行");
            if(currentWave + 1 == stageManager.stageData.WaveCount &&
                stageManager.stageData.IsBoss)
            {
                //ボス演出
                AdvanceBossWaveEffect();
            }
            blockSpawnerController.SpecifiedSpawn(currentWave);
            enemySpawnerController.DesignationSpawn(currentWave);
            waveText.ShowWaveText();
        }
        defeatedEnemy = 0;
        //ステージ移行アニメーション処理
        Time.timeScale = 1f;
    }
    public void DestroyEnemy()
    {
        defeatedEnemy++;
    }

    public void AdvanceWaveEffect()
    {
        SoundManager.Instance.PlaySE(12);
        backGround.transform.DOScale(new Vector3(2.5f, 2.5f, 2.5f), 2f)
            .OnComplete(() => backGround.transform.localScale = new Vector3(2.1f, 2.1f, 1f));
        SpriteRenderer bgSpriteRenderer = backGround.GetComponent<SpriteRenderer>();
        bgSpriteRenderer.DOFade(0, 2f)
            .OnComplete(() => bgSpriteRenderer.DOFade(1, 0f));
    }
    public void AdvanceBossWaveEffect()
    {
        SoundManager.Instance.PlaySE(11);
        SoundManager.Instance.StopBGM();
        Image redBlinkPanelSpriteRederer = redBlinkPanel.GetComponent<Image>();
        Image cutInPanelSpriteRenderer = cutInPanel.GetComponent<Image>();

        Utils.FlashScreen(redBlinkPanelSpriteRederer,0.6f, 1.0f, 3);

        cutInPanelSpriteRenderer.DOFade(0.7f, 1f)
        .OnComplete(() =>
        {
            bossText.DOFade(1f, 1f)
                .OnComplete(() =>
                {
                    bossText.DOFade(0f, 0.5f)
                        .OnComplete(() => cutInPanelSpriteRenderer.DOFade(0f, 0.5f));
                });
        });
        SoundManager.Instance.PlayBGM(2);
    }
}
