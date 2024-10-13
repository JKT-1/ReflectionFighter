using DG.Tweening;
using System.Threading;
using Unity.VisualScripting;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour
{
    //プレイヤーの移動制御スクリプト

    [SerializeField] float speed;
    [SerializeField] GameManager gameManager;
    [SerializeField] BallController ballController;


    //ステータス関連は専用クラスPlayerSettingからのクラス予定

    public PlayerData Data;

    Rigidbody2D rb;
    Collider2D col;
    Vector2 pos;
    private GameObject currentEffect;
    private float _halfObjectWidth;
    private bool _isMovingLeft = true;
    private bool _isMovingRight = true;
    private bool oneShot = false;
    private bool flipped = false;
    //チャージ用SEのフラグ
    private bool chargeMax = false;


    //TODO 必要に応じてプレイヤーデータに統合予定

    //再度攻撃可能時間
    public float attackTimer;
    //現在のチャージ量
    public float currentCharge = 0.0f;
    //前のチャージ量
    public float previousCharge = 0.0f;
    //攻撃時クールタイム
    public float attackCoolTime;
    //次に攻撃可能な時間
    public float nextAttackTime = 0;

    //チャージ状態移行条件
    public float holdDuration = 0.5f;

   

    //跳ね返す時の角度を決める矢印
    public GameObject arrow;

    Animator playerAnim;

    //攻撃用キー
    public KeyCode attackKey = KeyCode.Space;
    
    public enum State
    {
        Idle,
        Charging,
        Attack
    }

    public State state;

    void Start()
    {

    }

    void Update()
    {
        MovingControll();
        Charge();
        Attack();
        PlayerFlip();
        UpdateAnim();
    }

    public void Init(GameManager gameManager, PlayerData data,BallController ballController)
    {
        rb = GetComponent<Rigidbody2D>();
        //col = GetComponent<Collider2D>();
        playerAnim = GetComponent<Animator>();

        this.gameManager = gameManager;
        this.ballController = ballController;
        this.Data = data;

        if (col != null)
        {
            _halfObjectWidth = (col.bounds.size.x / 2);

            col.enabled = false;
        }

        pos = rb.position;
        attackTimer = 0f;
        attackCoolTime = Data.AttackCoolTime;
        state = State.Idle;
    }

    private void MovingControll()
    {
        // 矢印が押された時に移動する
        float horizontal = Input.GetAxis("Horizontal");

        // オブジェクトが画面端に到達した場合、その方向への移動を無効にする
        if (rb.position.x <= gameManager.leftEnd + _halfObjectWidth + 0.1f)
        {
            _isMovingLeft = false;
        }
        else
        {
            _isMovingLeft = true;
        }

        if (rb.position.x >= gameManager.rightEnd - _halfObjectWidth - 1.2f)
        {
            _isMovingRight = false;
        }
        else
        {
            _isMovingRight = true;
        }

        // 移動制御
        if (horizontal < 0 && _isMovingLeft)
        {
            pos.x += horizontal * speed * Time.deltaTime;
        }
        else if (horizontal > 0 && _isMovingRight)
        {
            pos.x += horizontal * speed * Time.deltaTime;
        }

        // 位置の更新
        rb.position = pos;
    }

    // ダメージ
    public void Damage(float attack)
    {
        // 非アクティブなら抜ける
        if (!enabled) return;

        int damage = (int)attack - (int)Data.Defense;
        if(damage < 0)
        {
            damage = 0;
        }
        Debug.Log("最終ダメージ決定" + damage);
        SoundManager.Instance.PlaySE(9);

        Data.HP -= damage;


        // ゲームオーバー
        if (0 >= Data.HP)
        {
            Debug.Log("ゲームオーバー");

            // 操作できないようにする
            SetEnabled(false);

           gameManager.DispPanelGameOver();
        }
    }

    //アタックの判定
    void Attack()
    {
        //キーが離された時に攻撃
        if (Input.GetKeyUp(attackKey) && !ballController.ballSet && Time.time >= nextAttackTime)
        {
            previousCharge = currentCharge;
            currentCharge = 0;
            //col.enabled = true;
            state = State.Attack;
            SoundManager.Instance.PlaySE(14);
            //TODO 対応する装備アビリィに変更予定
            VFXManager.Instance.PlayEffect(this.gameObject.transform,0);
            attackTimer = Data.AttackActivationTime;
            nextAttackTime = Time.time + attackCoolTime;
        }
        else if (!Input.GetKeyUp(attackKey) && state != State.Charging)
        {
            state = State.Idle;
            if (attackTimer <= 0)
            {
                //col.enabled = false;
            }
        }

        //if(attackTimer > 0f)
        //{
        //    attackTimer -= Time.deltaTime;

        //}
    }

    //チャージ処理
    public void Charge()
    {
        if (Input.GetKey(KeyCode.Space) && !ballController.ballSet)
        {
            if (currentEffect == null)
            {
                currentEffect = VFXManager.Instance.SpawnAndPlayEffectReturn(this.gameObject.transform, 2);
            }
            //col.enabled = false;
            state = State.Charging;
            StartCoroutine(ChargeCalc());
            if (oneShot == false)
            {
                Debug.Log("チャージ攻撃!");
                SoundManager.Instance.PlaySELoop(6);
                oneShot = true;
            }
            if(currentCharge == Data.MaxCharge && chargeMax == false)
            {
                SoundManager.Instance.PlaySE(18);
                chargeMax = true;
            }
        }
        else
        {
            chargeMax = false;
            if(currentEffect != null)
            {
                Destroy(currentEffect);
            }
            SoundManager.Instance.StopSELoop();
            oneShot = false;
        }
    }

    IEnumerator ChargeCalc()
    {
        currentCharge += Data.ChargeRate * Time.deltaTime;
        currentCharge = Mathf.Clamp(currentCharge, 0, Data.MaxCharge);
        yield return null;
    }

    //プレイヤーをキーを押して反転させる
    public void PlayerFlip()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            float previousRotation = arrow.transform.rotation.z;
            arrow.transform.parent = null;
            //プレイヤーを反転
            Vector2 scale = transform.localScale;
            scale.x *= -1;
            transform.localScale = scale;
            flipped = !flipped;
            arrow.transform.parent = gameObject.transform;
            Vector3 currentRotation = arrow.transform.eulerAngles;
            currentRotation.z = previousRotation;
            arrow.transform.eulerAngles = currentRotation;
            arrow.transform.position = new Vector3(gameObject.transform.position.x - 0.0005f, gameObject.transform.position.y + 1.4f, 0f);
            arrow.GetComponent<ArrowController>().currentAngle = 0;
        }
    }

    //アニメーションを管理するメソッド
    void UpdateAnim()
    {
        if(state == State.Attack)
        {
            playerAnim.SetTrigger("IsAttack");
        }
    }


    // アップデート停止
    public void SetEnabled(bool enabled = true)
    {
        this.enabled = enabled;
    }
}
