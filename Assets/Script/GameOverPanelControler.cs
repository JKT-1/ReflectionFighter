using DG.Tweening;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameOverPanelControler : MonoBehaviour
{

    // 背景
    [SerializeField] Image panelGameOverBG;

    [SerializeField] Text textTimeResult;

    [SerializeField] Text textScoreResult;

    // 終了ボタン
    [SerializeField] Button buttonDone;

    // パネル上の全テキスト
    List<Text> resultTexts;

    GameManager gameManager;

    // 初期化
    public void Init(GameManager gameManager)
    {
        this.gameManager = gameManager;
        resultTexts = new List<Text>();

        // 全テキストを取得
        foreach (var i in gameObject.GetComponentsInChildren<Text>())
        {
            resultTexts.Add(i);
        }
    }

    // テキストを複製して新しいｙ座標をセット
    Text duplicateText(Text parent, string dispText, float y)
    {
        GameObject obj = Instantiate(parent.gameObject, transform);
        Text text = obj.GetComponent<Text>();
        text.color = Color.white;
        text.text = dispText;

        // y座標セット
        Vector3 pos = text.rectTransform.anchoredPosition;
        pos.y = y;
        text.rectTransform.anchoredPosition = pos;

        return text;
    }

    // パネル表示
    public void DispPanel()
    {
        // 生存時間
        textTimeResult.text = Utils.GetTextTimer(gameManager.gameTimer);

        //スコア
        textScoreResult.text = "" + gameManager.score;

        // 順番に表示
        Sequence seq = DOTween.Sequence();
        float dispTime = 1.5f;

        // BG
        Utils.SetAlpha(panelGameOverBG, 0);
        seq.Append(panelGameOverBG.DOFade(1, dispTime));

        // このパネル
        Image panelGameOver = gameObject.GetComponent<Image>();
        Utils.SetAlpha(panelGameOver, 0);
        seq.Append(panelGameOver.DOFade(1, dispTime));

        // 全テキスト
        for (int i = 0; i < resultTexts.Count; i++)
        {
            var item = resultTexts[i];
            Utils.SetAlpha(item, 0);

            // 1つ目のテキスト
            if (0 == i)
            {
                seq.Append(item.DOFade(1, dispTime));
            }
            // それ以外は1つ目に合わせる
            else
            {
                seq.Join(item.DOFade(1, dispTime));
            }
        }

        // 閉じるボタンと子オブジェクト
        Utils.SetAlpha(buttonDone, 0);

        // 表示し終わったらリスナーを登録
        seq.Append(buttonDone.image.DOFade(1, dispTime)
            .OnComplete(() =>
            {
                buttonDone.onClick.AddListener(gameManager.LoadSceneTitle);
                // ボタンを選択状態にする
                buttonDone.Select();
            }));

        foreach (var item in buttonDone.GetComponentsInChildren<Graphic>())
        {
            seq.Join(item.DOFade(1, dispTime));
        }

        // 再生
        seq.Play().SetUpdate(true);

        // 全面に表示
        panelGameOverBG.transform.SetAsLastSibling();
        transform.SetAsLastSibling();

        // パネル表示
        panelGameOverBG.gameObject.SetActive(true);
        gameObject.SetActive(true);
    }
}
