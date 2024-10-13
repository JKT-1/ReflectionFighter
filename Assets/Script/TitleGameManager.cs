using UnityEngine;
using UnityEngine.SceneManagement;

public class TitleGameManager : MonoBehaviour
{
    public void OnClickStart()
    {
        SoundManager.Instance.PlaySE(0);
        // ゲームシーンへ
        SceneManager.LoadScene("FirstMapScene");
    }
    public void QuitGame()
    {
        // ビルド後のアプリケーションを終了
        Application.Quit();

        // Unityエディタ上での動作確認用
        #if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
}
