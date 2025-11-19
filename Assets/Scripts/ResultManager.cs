using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class ResultManager : MonoBehaviour
{
    public TextMeshProUGUI resultText;
    public TextMeshProUGUI messageText;

    //メッセージ設定用のpublic変数（任意で変更可能）
    [Header("メッセージ設定")]
    public string perfectMessage = "パーフェクト！すごい！";
    public string greatMessage = "とてもよくできました";
    public string goodMessage = "もう少しで合格！";
    public string badMessage = "また挑戦してみよう";

    void Start()
    {
        int score = QuizResultData.score;
        int total = QuizResultData.totalQuestions;
        float accuracy = (float)score / total * 100f;

        //結果を表示
        resultText.text = $"ジャンル: {QuizResultData.genre}\n" +
                          $"正解数: {score}/{total}\n" +
                          $"正解率: {accuracy:F1}%";

        //public関数でメッセージを取得
        messageText.text = GetResultMessage(accuracy);
    }

    //結果メッセージを返す関数（publicにして外部からも呼び出せる）
    public string GetResultMessage(float accuracy)
    {
        if (accuracy >= 100f)
            return perfectMessage;
        else if (accuracy >= 80f)
            return greatMessage;
        else if (accuracy >= 50f)
            return goodMessage;
        else
            return badMessage;
    }

    //ボタン処理
    public void OnRetryButton()
    {
        SceneManager.LoadScene("QuizScene");
    }

    public void OnTitleButton()
    {
        SceneManager.LoadScene("SelectScene"); //タイトル作ったらここ変える
    }
}
