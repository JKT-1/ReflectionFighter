using UnityEngine;
using System.Collections.Generic;

public class VFXManager : MonoBehaviour
{
    public static VFXManager Instance;

    void Awake()
    {
        // もし無ければセットする
        if (null == Instance)
        { 

            // 最初に作られたオブジェクトをセットする
            Instance = this;
            // シーンをまたいでもオブジェクトを削除しない
            //DontDestroyOnLoad(this.gameObject);
        }
        // 2回目以降に生成されたオブジェクトは削除する
        else
        {
            Destroy(this.gameObject);
        }
    }

    //エフェクト格納用
    [SerializeField] List<GameObject> effectPrefab;

    public GameObject parentEffect;

    public void PlayEffect(Transform transform,int id)
    {
        Instantiate(effectPrefab[id],transform);
    }
    public void PlayEffect(Transform transform,int id,bool flipped)
    {
        if (flipped)
        {
            Vector2 scale = effectPrefab[id].transform.localScale;
            scale.x *= -1f;
            effectPrefab[id].transform.localScale = scale;
            Instantiate(effectPrefab[id], transform);
        }
        else
        {
            Instantiate(effectPrefab[id], transform);
        }
    }
    public void SpawnAndPlayEffect(Transform transform,int id)
    {
        GameObject effect = Instantiate(effectPrefab[id], transform);
        //生成用プレハブの子要素に指定
        effect.transform.SetParent(parentEffect.transform);

        // エフェクトのスケールを固定値に設定
        Vector3 fixedScale = new Vector3(1.5f, 1.5f, 1.5f); // 固定したいサイズに設定
        effect.transform.localScale = fixedScale;
    }

    public GameObject SpawnAndPlayEffectReturn(Transform transform, int id)
    {
        GameObject effect = Instantiate(effectPrefab[id], transform);
        //生成用プレハブの子要素に指定
        effect.transform.SetParent(parentEffect.transform);

        // エフェクトのスケールを固定値に設定
        Vector3 fixedScale = new Vector3(1.5f, 1.5f, 1.5f); // 固定したいサイズに設定
        effect.transform.localScale = fixedScale;

        return effect;
    }
}
