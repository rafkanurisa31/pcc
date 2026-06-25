using UnityEngine;
using UnityEngine.UI;

public class GameSelesai : MonoBehaviour
{
    public Text Teks_Score, Teks_TotalScore;

    void Start()
    {
        if (Data.DataScore >= PlayerPrefs.GetInt("score", 0))
        {
            PlayerPrefs.SetInt("score", Data.DataScore);
            PlayerPrefs.Save();
        }

        Teks_Score.text = Data.DataScore.ToString();
        Teks_TotalScore.text = PlayerPrefs.GetInt("score", 0).ToString();
    }
}