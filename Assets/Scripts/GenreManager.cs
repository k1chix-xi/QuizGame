using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GenreManager : MonoBehaviour
{
    public static GenreManager Instance;
    public string SelectedGenre = "全ジャンル";

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // シーンをまたいでも削除されない
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void SetGenre(string genre)
    {
        SelectedGenre = genre;
    }
}
