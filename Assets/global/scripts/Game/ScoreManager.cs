using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance { get; private set; }


    private const string LatestScoreKey = "LatestScore";
    private const string FirstScoreKey = "TopScore1";
    private const string SecondScoreKey = "TopScore2";
    private const string ThirdScoreKey = "TopScore3";

    public float LatestScore { get; private set; }

    public float[] TopScores { get; private set; } = new float[3];


    public float GetLatestScore() => LatestScore;
    public float[] GetTopScores() => TopScores;

    private void Awake()
    {
        // Singleton setup
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        LoadScores();
    }
    private void OnEnable()
    {
        GlobalGameEvents.OnSaveFinalScore += HandleGettingNewScore;
    }

    private void OnDisable()
    {
        GlobalGameEvents.OnSaveFinalScore -= HandleGettingNewScore;
    }

    private void HandleGettingNewScore(float score)
    {
        SetLatestScore(score);
    }

   

    public void SetLatestScore(float score)
    {
        LatestScore = score;

        PlayerPrefs.SetFloat(LatestScoreKey, LatestScore);
        PlayerPrefs.Save();
        SaveLatestScore();
    }

    public void SaveLatestScore()
    {
        for (int i = 0; i < TopScores.Length; i++)
        {
            if (LatestScore > TopScores[i])
            {
                // Shift lower scores down
                for (int j = TopScores.Length - 1; j > i; j--)
                {
                    TopScores[j] = TopScores[j - 1];
                }

                TopScores[i] = LatestScore;
                break;
            }
        }

        SaveScores();
    }

    private void SaveScores()
    {
        PlayerPrefs.SetFloat(FirstScoreKey, TopScores[0]);
        PlayerPrefs.SetFloat(SecondScoreKey, TopScores[1]);
        PlayerPrefs.SetFloat(ThirdScoreKey, TopScores[2]);

        PlayerPrefs.Save();
    }

    private void LoadScores()
    {
        LatestScore = PlayerPrefs.GetFloat(LatestScoreKey, 0f);

        TopScores[0] = PlayerPrefs.GetFloat(FirstScoreKey, 0f);
        TopScores[1] = PlayerPrefs.GetFloat(SecondScoreKey, 0f);
        TopScores[2] = PlayerPrefs.GetFloat(ThirdScoreKey, 0f);
    }

    public void ResetScores()
    {
        LatestScore = 0f;
        TopScores = new float[3];

        PlayerPrefs.DeleteKey(LatestScoreKey);
        PlayerPrefs.DeleteKey(FirstScoreKey);
        PlayerPrefs.DeleteKey(SecondScoreKey);
        PlayerPrefs.DeleteKey(ThirdScoreKey);

        PlayerPrefs.Save();
    }
}
