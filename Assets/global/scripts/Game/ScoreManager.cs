using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance { get; private set; }


    private const string LatestScoreKey = "LatestScore";
    private const string FirstScoreKey = "TopScore1";
    private const string SecondScoreKey = "TopScore2";
    private const string ThirdScoreKey = "TopScore3";

    // PlayerPrefs keys for the initials saved next to each top score (e.g. "HM")
    private const string FirstInitialsKey = "TopInitials1";
    private const string SecondInitialsKey = "TopInitials2";
    private const string ThirdInitialsKey = "TopInitials3";

    public float LatestScore { get; private set; }

    public float[] TopScores { get; private set; } = new float[3];

    // Initials for each top score, in the same order as TopScores (0 = 1st place)
    public string[] TopInitials { get; private set; } = { "--", "--", "--" };

    // Which slot (0, 1 or 2) the latest score landed in. -1 = didn't make the top 3
    public int LatestRank { get; private set; } = -1;


    public float GetLatestScore() => LatestScore;
    public float[] GetTopScores() => TopScores;
    public string[] GetTopInitials() => TopInitials;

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
        LatestRank = -1; // assume it didn't place until we find a spot

        for (int i = 0; i < TopScores.Length; i++)
        {
            if (LatestScore > TopScores[i])
            {
                // Shift lower scores down
                for (int j = TopScores.Length - 1; j > i; j--)
                {
                    TopScores[j] = TopScores[j - 1];
                    TopInitials[j] = TopInitials[j - 1]; // initials move down with their score
                }

                TopScores[i] = LatestScore;
                TopInitials[i] = "--"; // placeholder until the player enters their initials
                LatestRank = i;          // remember which slot is theirs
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

        // Save the initials alongside the scores
        PlayerPrefs.SetString(FirstInitialsKey, TopInitials[0]);
        PlayerPrefs.SetString(SecondInitialsKey, TopInitials[1]);
        PlayerPrefs.SetString(ThirdInitialsKey, TopInitials[2]);

        PlayerPrefs.Save();
    }

    private void LoadScores()
    {
        LatestScore = PlayerPrefs.GetFloat(LatestScoreKey, 0f);

        TopScores[0] = PlayerPrefs.GetFloat(FirstScoreKey, 0f);
        TopScores[1] = PlayerPrefs.GetFloat(SecondScoreKey, 0f);
        TopScores[2] = PlayerPrefs.GetFloat(ThirdScoreKey, 0f);

        // Load saved initials ("--" if none saved yet)
        TopInitials[0] = PlayerPrefs.GetString(FirstInitialsKey, "--");
        TopInitials[1] = PlayerPrefs.GetString(SecondInitialsKey, "--");
        TopInitials[2] = PlayerPrefs.GetString(ThirdInitialsKey, "--");
    }

    // Called by the initials entry screen when the player presses A to confirm.
    // Puts the initials next to the score they just set, then saves.
    public void SetLatestInitials(string initials)
    {
        if (LatestRank < 0) return; // score didn't make the top 3, nothing to save

        TopInitials[LatestRank] = initials;
        SaveScores();
    }

    public void ResetScores()
    {
        LatestScore = 0f;
        TopScores = new float[3];
        TopInitials = new string[] { "--", "--", "--" };
        LatestRank = -1;

        PlayerPrefs.DeleteKey(LatestScoreKey);
        PlayerPrefs.DeleteKey(FirstScoreKey);
        PlayerPrefs.DeleteKey(SecondScoreKey);
        PlayerPrefs.DeleteKey(ThirdScoreKey);
        PlayerPrefs.DeleteKey(FirstInitialsKey);
        PlayerPrefs.DeleteKey(SecondInitialsKey);
        PlayerPrefs.DeleteKey(ThirdInitialsKey);

        PlayerPrefs.Save();
    }
}