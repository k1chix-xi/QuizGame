//using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro; //TextMeshProの使用に必要
using System.Linq;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;

[System .Serializable]
public class Question
{
    public string questionText; //質問文
    public string[] options; //選択肢の配列
    public int correctAnswerIndex; //正解の選択肢のインデックス

    //public string genre; //ジャンル　assetsごとの管理となったため不必要
    public string explanation; // 解説

   

}

public class QuizManager : MonoBehaviour
{
    //正解、不正解のメッセージを定数として定義する
    private const string CORRECT_MESSAGE = "正解！";
    private const string INCORRECT_MESSAGE = "不正解...";
    private const string ALL_QUESTIONS_COMPLETED_MESSAGE = "すべての問題が終了しました。";

    public TextMeshProUGUI questionText;//質問文を表示するテキスト
    public TextMeshProUGUI resultText; //成否を表示するテキスト
    public TextMeshProUGUI explanationText; // 解説表示用
    public TextMeshProUGUI scoreText;//正解数表示用
    public Button[] optionButtons; //選択肢のボタン配列
    public Button nextButton; //「次へ」ボタン
    //public Question[] question; //クイズを格納する配列 
    public QuestionListSO[] questionLists; // ジャンル別 SO 配列（Inspector で設定）


    public static string selectedGenre = "全ジャンル"; // デフォルトは全ジャンル




    public static int maxQuestions = 5; //出題する問題の数の設定




    private Question[] questionPool; //ランダムに選ばれた問題のプール
    private int CurrentQuestionIndex = 0;//現在の質問のインデックス
    private bool isAnswered = false; // 🔹 回答済みかどうか
    private int score = 0;
    //public float resultDisplayTime = 1f; //成否を表示する時間 



    // Start is called before the first frame update
    void Start()
    {
        // 🔸 ジャンル選択シーンで選ばれたジャンルを取得
        selectedGenre = QuizGameManager.SelectedGenre;
        Debug.Log("選択されたジャンル: " + selectedGenre);

        //問題数も取得する
        maxQuestions = QuizGameManager.MaxQuestions;
        Debug.Log("出題数: " + maxQuestions);

        //選ばれたジャンルのSOを探す
        QuestionListSO useList = null;

        if (selectedGenre == "全ジャンル")
        {
            // 全ジャンル → 全SOの questions を結合
            List<Question> all = new List<Question>();//すべての問題を入れるために空のリストを作成
            foreach (var list in questionLists)　//すべてのジャンルごとのSOを順番にとる
                all.AddRange(list.questions);//問題配列をまとめてallに突っ込む
            useList = ScriptableObject.CreateInstance<QuestionListSO>();　//一時的なSOの生成
            useList.questions = all.ToArray();//まとめた問題をクイズに出す
        }
        else
        {
            //特定のジャンルがある場合
            foreach (var list in questionLists)　//リストにあるジャンル
            {
                if (list.genre == selectedGenre)
                {
                    useList = list;　//選ばれたジャンルがリストにあればループ終了
                    break;
                }
            }
        }

        if (useList == null)　//リストが空な場合また、該当したジャンルが見つからなかった場合
        {
            Debug.LogError("ジャンルに対応する ScriptableObject が見つかりません: " + selectedGenre);
            return;
        }

        //シャッフルして抽出
        var pool = useList.questions.OrderBy(q => Random.value).ToArray();
        questionPool = pool.Take(maxQuestions).ToArray();

        nextButton.gameObject.SetActive(false);
        nextButton.onClick.AddListener(OnNextButtonPressed);



        //旧　問題の管理方法

        // ジャンルに応じてクイズを抽出
        /* var filteredQuestions = selectedGenre == "全ジャンル";
             ? question
             : question.Where(q => q.genre == selectedGenre).ToArray();

         // 抽出された中からランダムに出題
         questionPool = filteredQuestions
         //設定された数の問題をランダムに抽出し、プールに格納
         //questionPool = question
             .OrderBy(q => Random.value) //ランダムに並び替える
             .Take(maxQuestions)　       //指定された数の問題を摘出
             .ToArray();

         nextButton.gameObject.SetActive(false); // 🔹 最初は非表示
         nextButton.onClick.AddListener(OnNextButtonPressed);
             */



        UpdateScoreText();
        //最初の質問を表示
        DisplayNextQuestion();
    }

    void DisplayNextQuestion()
    {
        //成否テキストをクリア
        resultText.text = " ";

        explanationText.text = " "; //解説テキストをクリア
        nextButton.gameObject.SetActive(false); //「次へ」ボタンを隠す
        isAnswered = false;

        //クイズが残っている場合は次の問題を表示
        if (CurrentQuestionIndex < questionPool.Length)
        {
            //現在の質問を取得
            Question CurrentQuestion = questionPool[CurrentQuestionIndex];
            questionText.text = CurrentQuestion.questionText; //質問文を設定

            //選択肢をシャッフルし、ボタンに設定
            var shuffledOptions = CurrentQuestion.options
            .Select((option, index) => new { option, index }) //元のインデックスを保持
            .OrderBy(x => Random.value) //ランダムにシャッフル
            .ToArray();

            //各ボタンにシャッフルされた選択肢を設定
            for (int i = 0; i < optionButtons.Length; i++)
            {
                var optionData = shuffledOptions[i]; //現在の選択肢データ
                optionButtons[i].GetComponentInChildren <TextMeshProUGUI>().text = optionData.option;//ボタンに選択肢を設定

                //以前のリスナーを削除し。クリック時の処理を設定
                optionButtons[i].onClick.RemoveAllListeners();

                //ボタンの選択肢が正解かどうかを判定するリスナー追加
                bool isCorrect = optionData.index == CurrentQuestion.correctAnswerIndex;
                optionButtons[i].onClick.AddListener(() =>OnOptionSelected(isCorrect, CurrentQuestion));
                optionButtons[i].interactable = true; // 🔹 有効化
            }


        }
        else
        {
            questionText.text = "";
            resultText.text = ALL_QUESTIONS_COMPLETED_MESSAGE;
            explanationText.text = "";
            nextButton.gameObject.SetActive(false);


            //2秒後にリザルトシーンへ移行
            StartCoroutine(WaitAndShowResult(2f));
        }

        IEnumerator WaitAndShowResult(float delay)
        {
            yield return new WaitForSeconds(delay);

            ShowResult(); // 🔹 リザルトシーンへ
        }
    }

    void OnOptionSelected(bool isCorrect, Question currentQuestion)
    {
        if (isAnswered) return; // 🔹 二重クリック防止
        isAnswered = true;

        //選択が正解かどうか
        resultText.text = isCorrect ? CORRECT_MESSAGE : INCORRECT_MESSAGE;
        if (isCorrect)
        {
            score++; // スコアの加算
            Debug.Log("スコアの加算: " + score);
            UpdateScoreText(); // スコアUIを更新
        }
        explanationText.text = currentQuestion.explanation;

        // 🔹 選択肢ボタンを無効化
        foreach (var btn in optionButtons)
            btn.interactable = false;

        // 🔹 「次へ」ボタンを表示
        nextButton.gameObject.SetActive(true);

        //次の質問に進む
        // CurrentQuestionIndex++;

        //一定時間後に次の質問を表示するコルーチンを開始
        // StartCoroutine(HideResultAndDisplayNextQuestion());
    }

    void OnNextButtonPressed()
    {
        CurrentQuestionIndex++;
        DisplayNextQuestion();
    }

    void UpdateScoreText()
    {
        //正解数の記録
        if (scoreText != null)
        {
            scoreText.text = $"正解数: {score}";

        }
    }

    void ShowResult()
    {
        // 🔹 結果を保存
        QuizResultData.score = score;
        QuizResultData.totalQuestions = questionPool.Length;
        QuizResultData.genre = selectedGenre;

        // 🔹 リザルトシーンへ切り替え
        SceneManager.LoadScene("ResultScene");
    }


    /* IEnumerator HideResultAndDisplayNextQuestion()
     {
         //指定された秒数待機
         yield return new WaitForSeconds(resultDisplayTime);

         //成否メッセージをクリア
         resultText.text = " ";

         //次の質問を表示
         DisplayNextQuestion();
     }
    */
}
