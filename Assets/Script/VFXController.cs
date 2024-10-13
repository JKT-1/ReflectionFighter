using UnityEngine;

public class VFXController : MonoBehaviour
{
    Collider2D collider;

    private void Start()
    {
        if (GetComponent<Collider2D>())
        {
            collider = GetComponent<Collider2D>();
        }
    }
    //アニメーションの終了時に呼び出される関数
    public void OnAnimationEnd()
    {
        // ゲームオブジェクトを削除
        Destroy(gameObject);
    }

    //private void OnCollisionEnter2D(Collision2D collision)
    //{
    //    if (collision.gameObject.CompareTag("Ball"))
    //    {
    //        collider.enabled = false;
    //    }
    //}
}
