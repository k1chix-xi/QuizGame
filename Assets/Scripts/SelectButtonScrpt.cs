using UnityEngine;
using UnityEngine.SceneManagement;

public class SelectButtonScrpt : MonoBehaviour
{
    public int maxQuestions = 5; // インスペクターで設定可能に

    public void OnSelectGenre(string genreName)
    {
        // 値を保存
        QuizGameManager.SelectedGenre = genreName;
        QuizGameManager.MaxQuestions = maxQuestions;

        // シーン遷移
        SceneManager.LoadScene("QuizScene");
    }
}
