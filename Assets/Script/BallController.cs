using UnityEngine;

public class BallController : MonoBehaviour
{

    [SerializeField]float defaultSpeed; //ボールの初期速度
    [SerializeField] float ballSize;
    [SerializeField] GameObject player;
    [SerializeField] Transform arrow;

    private Rigidbody2D rb2d;
    public Rigidbody2D Rb2d { get { return rb2d; } set { rb2d = value; }  }
   private new Renderer renderer;

    public float speed; //ボールの速度
    public float previousSpeed;

    public float maxSpeed;

    // 反射角度を制御する係数を設定
    public float reflectionAngleFactor = 0.3f;

    public float minVerticalSpeed = 0.5f; //垂直速度の最小値

    private bool _canCollide = true; //パドルとの衝突を許可するフラグ

    public bool ballSet = true;

    private bool ballPlayShotSE = false;

    private float decelerationTimer;

    private PlayerController playerController;

    //プレイヤーのArrowから角度を取得と、ベクトル変換用
    public float reflectionAngle;

    Vector2 forceDirection;


    // Update is called once per frame
    void Update()
    {
        if (player&&ballSet)
        {
            transform.position = new Vector2(player.transform.position.x, player.transform.position.y + 0.5f);
        }

        if (Input.GetKeyDown(KeyCode.E)&&ballSet)
        {
            LaunchBall();
        }

        reflectionAngle = arrow.transform.rotation.eulerAngles.z;

        // 角度をラジアンに変換
        float angleRad = reflectionAngle * Mathf.Deg2Rad;

        // 角度から方向ベクトルを計算
        forceDirection = new Vector2(-Mathf.Sin(angleRad), Mathf.Cos(angleRad));

        speed = rb2d.velocity.magnitude;

        if (rb2d.velocity.magnitude > 5f)
        {
            if (!ballPlayShotSE)
            {
                SoundManager.Instance.PlaySE(17);
                ballPlayShotSE = true;
            }
        }
        else
        {
            ballPlayShotSE = false;
        }

        BallSpeedControll();
    }

    //初期化処理
    public void Init(GameObject player,Transform arrow)
    {
        this.player = player;
        this.arrow = arrow;
        renderer = GetComponent<Renderer>();
        rb2d = GetComponent<Rigidbody2D>();
        playerController = player.GetComponent<PlayerController>();

        Utils.SetAlpha(renderer.material, 0f);
        ballSet = true;
        reflectionAngle = arrow.transform.rotation.eulerAngles.z;
        
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        SoundManager.Instance.PlaySE(1);

        // 衝突点の法線ベクトルを取得
        Vector2 normal = collision.contacts[0].normal;

        if (collision.gameObject.CompareTag("Wall") && _canCollide)
        {
            speed += 0.5f;
            //衝突を無効にする
            _canCollide = false;
            Invoke("ResetCollision", 0.5f);
        }

        if (collision.gameObject.CompareTag("Player") && _canCollide)
        {
            //衝突を無効にする
            _canCollide = false;

            // 現在の速度ベクトル
            Vector2 incomingVelocity = rb2d.velocity;

            // 法線ベクトルに基づいて反射方向を計算
            Vector2 reflectedVelocity = Vector2.Reflect(incomingVelocity, normal);

            // 反射方向を指定した角度に調整
            float angleBetween = Vector2.SignedAngle(reflectedVelocity, forceDirection);
            Vector2 newDirection = Quaternion.Euler(0, 0, angleBetween) * reflectedVelocity;

            float totalSpeed = speed + playerController.previousCharge;
            totalSpeed = Mathf.Clamp(totalSpeed, 0, maxSpeed);

            Debug.Log("speedは"+speed+"currentChargeは"+ playerController.currentCharge+"totalSpeedは" + totalSpeed);
            decelerationTimer = playerController.previousCharge;

            previousSpeed = speed;
            // ボールの速度を更新
            rb2d.velocity = newDirection.normalized * totalSpeed;

            //前はrb2d.velocity = newDirection.normalized * rb2d.velocity.magnitude;

            Invoke("ResetCollision", 2.5f);
        }

        if (collision.gameObject.CompareTag("Enemy"))
        {
            var enemyController = collision.gameObject.GetComponent<EnemyController>();

            enemyController.Damage(playerController.Data.Attack,speed);
        }

        if(collision.gameObject.CompareTag("Block")|| collision.gameObject.CompareTag("AbilityBlock"))
        {
            if (collision.gameObject.TryGetComponent<BlockController>(out var blockController)){

                blockController.Damage(playerController.Data.Attack);
            }
            else
            {
                var abilityBlockController = collision.gameObject.GetComponent<AbilityBlockController>();

                abilityBlockController.Damage(playerController.Data.Attack);
            }
        }

        //ボールの水平移動によるループ阻止
        Vector2 vec = rb2d.velocity;
        if (0.25f > Mathf.Abs(vec.y))
        {
            if (0.0f <= (vec.x * vec.y))
                vec = Quaternion.Euler(0.0f, 0.0f, 15.0f) * vec;
            else
                vec = Quaternion.Euler(0.0f, 0.0f, -15.0f) * vec;
        }
        rb2d.velocity = vec;

        //速度低下によるループを阻止
        Vector2 vec2 = rb2d.velocity;
        if (Mathf.Abs(rb2d.velocity.y) < 1)
        {
            vec2.y = rb2d.velocity.y * 3;
        }
        if (Mathf.Abs(rb2d.velocity.x) < 1)
        {
            vec2.x = rb2d.velocity.x * 3;
        }

        rb2d.velocity = vec2;

    }

    //DeathWall専用
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("DeathWall"))
        {
            Debug.Log("ボールがDeathWallに衝突しました。");

            SoundManager.Instance.PlaySE(2);

            // HP減少処理
            //player.GetComponent<PlayerController>().Damage(1);
            //Debug.Log("HPは：" + player.GetComponent<PlayerController>().hp);
            float ratioDamage = (float)player.GetComponent<PlayerController>().Data.MaxHP * 0.33f;
            Debug.Log("ratioDamage"+ratioDamage);
            player.GetComponent<PlayerController>().Data.HP -= (int)Mathf.Ceil(ratioDamage);
            rb2d.velocity = Vector2.zero;
            Utils.SetAlpha(renderer.material, 0f);
            ballSet = true;
        }
    }

    //ボールを発射する関数
    void LaunchBall()
    {
        ballSet = false;
        Utils.SetAlpha(renderer.material, 1f);
        rb2d.AddForce(forceDirection * 300f);

        SoundManager.Instance.PlaySE(4);

        Debug.Log("発射");

    }

    void ResetCollision()
    {
        _canCollide = true;
    }

    //ボールの減速（チャージして加速した分を引く）
    void BallSpeedControll()
    {
        if (decelerationTimer > 0)
        {
            float reducedSpeed = speed - (playerController.Data.DecayRate * Time.deltaTime);
            rb2d.velocity = rb2d.velocity.normalized * Mathf.Max(reducedSpeed, previousSpeed); // 元のspeed以下にはならない
            decelerationTimer -= Time.deltaTime;
        }

        if (rb2d.velocity.magnitude < defaultSpeed)
        {
            rb2d.velocity += rb2d.velocity.normalized * 0.1f;
        }
    }
}
