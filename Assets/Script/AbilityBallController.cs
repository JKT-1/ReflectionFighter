using System.Runtime.CompilerServices;
using UnityEngine;

public class AbilityBallController : BaseAbility
{
    enum State
    {
        Alive,
        Dead
    }
    State state;
    private GameObject player;
    private void Start()
    {
        player = GameObject.FindWithTag("Player");
        Transform playerTransform = player.transform;
        if (playerTransform)
        {
            Shoot(playerTransform);
        }
    }

    private void Shoot(Transform playerTransform)
    {
        SoundManager.Instance.PlaySE(16);
        //プレイヤーの位置に向かう方向を計算
        Vector3 direction = (playerTransform.position - transform.position).normalized;

        //発射
        Rigidbody2D rb = gameObject.GetComponent<Rigidbody2D>();
        rb.velocity = direction * data.ShotSpeed;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("当たり判定検知"+ collision.gameObject.CompareTag("Player"));
        //TODO 使用するキャラIDから取得したATK参照にするかは未定
        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("攻撃!");
            int finalAttack = Random.Range((int)data.Attack-(int)data.CalcMin, (int)data.Attack+(int)data.CalcMax);
            Debug.Log("スライムの攻撃!"+ finalAttack);
            collision.gameObject.GetComponent<PlayerController>().Damage(finalAttack);
            setDead();
        }
    }

    public void setDead()
    {
        if (State.Alive != state) return;

        // 物理挙動を停止
        rb2d.simulated = false;

        Destroy(gameObject);

        state = State.Dead;
    }
}
