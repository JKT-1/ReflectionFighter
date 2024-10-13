using DG.Tweening;
using DG.Tweening.Core.Easing;
using System.Collections;
using UnityEngine;
using UnityEngine.Diagnostics;
using UnityEngine.SceneManagement;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{

    private static GameManager _instance;

    public static GameManager Instance
    {
        get
        {
            if (_instance == null)
            {
                // GameManagerオブジェクトが存在しない場合、新しく作成する
                _instance = new GameObject("GameManager").AddComponent<GameManager>();
            }
            return _instance;
        }
    }
    [SerializeField] Camera cam;
    [SerializeField] Transform textDamageParent;
    [SerializeField] Transform textDamageRateParent;
    [SerializeField] GameObject prefabTextDamage;
    [SerializeField] GameObject prefabTextDamageRate;

    public PlayerController player;
    public float leftEnd;
    public float rightEnd;
    public string playerDataFilePath;
    public string playerDataSave = "PlayerData.json";

    //タイマーテキスト
    [SerializeField] Text textTimer;
    //スコアテキスト
    [SerializeField] Text textScore;
    //HPスライダー
    [SerializeField] Slider lifeSlider;
    //経験値スライダー
    [SerializeField] Slider expSlider;
    //レベルテキスト
    [SerializeField] Text lvText;
    //チャージメーター
    [SerializeField] ChargeMeterController chargeMeterController;
    //ポーズボタン
    [SerializeField] Button poseButton;
    //ポーズパネル
    [SerializeField] GameObject posePanel;
    public float gameTimer;
    public float oldSeconds;

    //ブロック生成用スポナー
    [SerializeField] BlockSpawnerController blockSpawner;
    //エネミー生成用スポナー
    [SerializeField] EnemySpawnerController enemySpawner;

    //ボールコントローラー
    [SerializeField] BallController ballController;

    //ゲームオーバー
    [SerializeField] GameOverPanel gameOverPanel;

    //exp加算の速度
    [SerializeField] private float expAddDuration = 2f;

    //敵オブジェクトの親
    public GameObject parentEnemy;


    public int score;

    private void Awake()
    {
        // シングルトンのインスタンスが既に存在する場合、重複しないようにする
        if (_instance == null)
        {
            _instance = this;
            //DontDestroyOnLoad(gameObject); // シーンを跨いでもこのオブジェクトが破棄されないようにする
        }
        else
        {
            Destroy(gameObject); // インスタンスが既に存在する場合、このオブジェクトを破棄する
        }
        //プレイヤー作成
        int playerId = 100;//TODOキャラ選択画面で取ってくる予定
        player = PlayerSettings.Instance.CreatePlayer(playerId, this, ballController);
        player.Data.HP = player.Data.MaxHP;
        Debug.Log("playerのHPは" + player.Data.HP);
    }
    // TODO コンボ数実装
    void Start()
    {
        //カメラの初期設定
        float cameraSize = cam.orthographicSize;

        //画面縦横比(9:16)
        float aspect = (float)Screen.width/ (float)Screen.height;
        float cameraHeight = cameraSize * 2;
        float cameraWidth = cameraHeight * aspect;

        leftEnd = cam.transform.position.x - cameraWidth / 2;
        //rightEnd = cam.transform.position.x + cameraWidth / 2;

        playerDataFilePath = Application.dataPath + "/" + playerDataSave;

        // 初期設定
        oldSeconds = -1;
        score = 0;
        lifeSlider.maxValue = player.Data.HP;
        lvText.text = "Lv"+player.Data.Lv.ToString();
        chargeMeterController.Init(player);
        enemySpawner.Init(this);
        blockSpawner.Init(this);
        ballController.Init(player.gameObject,player.transform.GetChild(0).transform);
        gameOverPanel.Init(this);

        setUpExp();
        setEnabled();

        SoundManager.Instance.PlayBGM(1);
    }

    void Update()
    {
        updateGameTimer();
        updateGameScore();
        updateLife();
        LevelUp();
        gameOver();
    }

    //ダメージ表示
    public void DispDamage(GameObject target, float damage)
    {
        GameObject obj = Instantiate(prefabTextDamage, textDamageParent);
        obj.GetComponent<TextDamageController>().Init(target, damage);
    }
    //獲得ダメージレート表示
    public void DispDamageRate(GameObject target, float damageRate)
    {
        GameObject obj = Instantiate(prefabTextDamageRate, textDamageParent);
        obj.GetComponent<TextDamageRateController>().Init(target, damageRate);
    }

    // ゲームタイマー
    void updateGameTimer()
    {
        gameTimer += Time.deltaTime;

        // 前回と秒数が同じなら処理をしない
        int seconds = (int)gameTimer % 60;
        if (seconds == oldSeconds) return;

        textTimer.text = Utils.GetTextTimer(gameTimer);
        oldSeconds = seconds;
    }

    // ゲーム再開/停止
    void setEnabled(bool enabled = true)
    {
        this.enabled = enabled;
        Time.timeScale = (enabled) ? 1 : 0;
        player.SetEnabled(enabled);
    }

    // タイトルへ
    public void LoadSceneTitle()
    {
        DOTween.KillAll();
        SoundManager.Instance.StopBGM();
        SceneManager.LoadScene("TitleScene");
    }

    // ゲームオーバーパネルを表示
    public void DispPanelGameOver()
    {
        StartCoroutine(SoundManager.Instance.StopAndSwitchSE(20));
        // パネル表示
        gameOverPanel.DispPanel();
        // ゲーム中断
        setEnabled(false);
    }

    //ゲームスコア
    void updateGameScore()
    {
        textScore.text = "Score:" + score;
    }

    void updateLife()
    {
        lifeSlider.value = player.Data.HP;
    }

    void gameOver()
    {
        // ゲームオーバー
        if (0 >= player.Data.HP)
        {
            Debug.Log("ゲームオーバー");
            ballController.ballSet = false;
            // 操作できないようにする
            player.SetEnabled(false);

            EnemyClear();

            DispPanelGameOver();
        }
    }
    public void setUpExp()
    {
        expSlider.maxValue = player.Data.NeedExp;
        expSlider.value = player.Data.Exp;
    }

    public void updateExp()
    {
        StartCoroutine(AddExp());
        Debug.Log("player.Data.Exp" + player.Data.Exp);
        //キャラクター追加の場合は変更
        Utils.JsonSave(player.Data, playerDataFilePath);
        WaveManager.Instance.backToMapButton.SetActive(true);
    }
    private IEnumerator AddExp()
    {
        int previousLv = player.Data.Lv;
        int startValue =  (int)expSlider.value;
        int targetValue = startValue + StageManager.Instance.sumExp;
        Debug.Log("StageManager.Instance.sumExp" + StageManager.Instance.sumExp);
        Debug.Log("targetValue: " + targetValue);
        float elapsed = 0f;
        player.Data.Exp += StageManager.Instance.sumExp;

        while (elapsed < expAddDuration)
        {
            elapsed += Time.deltaTime;
            expSlider.value = Mathf.Lerp(startValue, targetValue, elapsed / expAddDuration); // 現在値から目標値まで
            yield return null;
        }

        // スライダーの最終値をセット
        expSlider.value = targetValue;

        // レベルアップの処理
        if (previousLv != player.Data.Lv)
        {
            lvText.text = "Lv" + previousLv + "　→　Lv" + player.Data.Lv;
            SoundManager.Instance.PlaySE(23);
            expSlider.value = 0; // レベルアップしたらスライダーをリセット
        }
    }
    public void LevelUp()
    {
        //TODO 必要exp
        if (player.Data.Exp >= player.Data.NeedExp)
        {
            float needExp = (float)player.Data.NeedExp * 1.2f;
            player.Data.NeedExp = (int)needExp;
            player.Data.Lv++;
            player.Data.Exp = 0;
            player.Data.BonusPoint += 3;
            //キャラクター追加の場合は変更
            Utils.JsonSave(player.Data, playerDataFilePath);
        }
    }

    public void ResetCharge()
    {
        player.currentCharge = 0;
    }

    public void EnemyClear()
    {
        foreach(Transform child in parentEnemy.transform)
        {
            Destroy(child.gameObject);
        }
    }

    //ポーズメニュー
    public void OnPose()
    {
        posePanel.SetActive(true);
        Time.timeScale = 0f; // ゲーム内時間を止める
    }

    public void ClosePose()
    {
        posePanel.SetActive(false);
        Time.timeScale = 1f; // ゲーム内時間を通常に戻すd
    }
}
