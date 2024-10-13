using DG.Tweening.Core.Easing;
using UnityEngine;

public class AbilityBlockController : BaseAbility
{
    enum State
    {
        Alive,
        Dead
    }
    State state;
    public void OnTriggerEnter2D(Collider2D collision)
    {

    }

    private void Start()
    {
        SoundManager.Instance.PlaySE(19);
        VFXManager.Instance.PlayEffect(this.gameObject.transform, 3);
    }

    public float Damage(float attack)
    {

        // 非アクティブ
        if (State.Alive != state) return 0;

        data.HP -= (int)attack;

        // 消滅
        if (0 > data.HP)
        {
            //TODO Utillsクラスによるスコア計算に変更予定(score*コンボ数)
            GameManager.Instance.score += data.Score;
            VFXManager.Instance.SpawnAndPlayEffect(this.gameObject.transform, 1);
            setDead();
        }

        // 計算後のダメージを返す(仮)
        return attack;
    }

    void setDead()
    {
        if (State.Alive != state) return;

        // 物理挙動を停止
        rb2d.simulated = false;

        SoundManager.Instance.PlaySE(3);
        //エフェクトが呼び出されないので少し遅延を入れる
        Destroy(gameObject);

        state = State.Dead;
    }
}
