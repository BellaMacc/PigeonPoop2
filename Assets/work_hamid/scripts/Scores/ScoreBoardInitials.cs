using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Utilities;

// Hamid's version of the teammate's ScoreBoard.cs, with initials.
// It goes on the Scores screen INSTEAD of ScoreBoard (the teammate's file stays untouched).
//
// What it does:
//   1. Shows the top 3 scores with initials, e.g. "HM   $ 170.19"
//   2. If the player's score made the top 3, opens the InitialsEntry picker
//   3. After initials are confirmed (or straight away if they didn't place),
//      any button goes back to the main menu, like the original ScoreBoard
public class ScoreBoardInitials : MonoBehaviour
{
    [Header("Score texts (same ones the old ScoreBoard used)")]
    [SerializeField] private TextMeshProUGUI firstPlaceText;
    [SerializeField] private TextMeshProUGUI secondPlaceText;
    [SerializeField] private TextMeshProUGUI thirdPlaceText;
    [SerializeField] private TextMeshProUGUI playerScore;

    [Header("The initials picker (InitialsEntry script)")]
    [SerializeField] private InitialsEntry initialsEntry;

    [Header("Optional: 'Press any button to continue' text, shown when ready to leave")]
    [SerializeField] private GameObject continuePrompt;

    // Small pause before "any button" works, so the A press that confirmed
    // the initials doesn't instantly skip the screen
    [SerializeField] private float leaveDelay = 0.4f;

    // Using Start (not Awake) so InitialsEntry has already hidden itself first
    private void Start()
    {
        if (continuePrompt != null) continuePrompt.SetActive(false);

        RefreshRows();

        ScoreManager sm = ScoreManager.Instance;

        // LatestRank is 0, 1 or 2 if the score made the top 3, otherwise -1
        if (sm != null && sm.LatestRank >= 0 && initialsEntry != null)
        {
            initialsEntry.OnConfirmed += HandleInitialsConfirmed;
            initialsEntry.Show(sm.LatestRank);
        }
        else
        {
            // Didn't make the top 3: no initials, just allow leaving
            StartCoroutine(EnableLeaving());
        }
    }

    private void OnDestroy()
    {
        // Stop listening when the scene unloads
        if (initialsEntry != null) initialsEntry.OnConfirmed -= HandleInitialsConfirmed;
    }

    // Runs after the player presses A (or Enter) on the picker
    private void HandleInitialsConfirmed()
    {
        RefreshRows(); // the rows now show the new initials
        StartCoroutine(EnableLeaving());
    }

    // Writes the top 3 (initials + money) and the player's score into the texts
    private void RefreshRows()
    {
        ScoreManager sm = ScoreManager.Instance;
        if (sm == null)
        {
            Debug.LogWarning("ScoreBoardInitials: no ScoreManager. Press Play from the Core scene.");
            return;
        }

        float[] scores = sm.GetTopScores();
        string[] initials = sm.GetTopInitials();

        firstPlaceText.text = FormatRow(initials[0], scores[0]);
        secondPlaceText.text = FormatRow(initials[1], scores[1]);
        thirdPlaceText.text = FormatRow(initials[2], scores[2]);

        // "F2" = always 2 decimals, so 155 shows as 155.00
        playerScore.text = "$ " + sm.GetLatestScore().ToString("F2");
    }

    // e.g. "HM   $ 170.19"
    private string FormatRow(string initials, float score)
    {
        return initials + "   $ " + score.ToString("F2");
    }

    // Waits a moment (real time, works even if the game is paused),
    // then the next button press goes back to the main menu
    private IEnumerator EnableLeaving()
    {
        yield return new WaitForSecondsRealtime(leaveDelay);

        if (continuePrompt != null) continuePrompt.SetActive(true);

        InputSystem.onAnyButtonPress.CallOnce(_ => GoToMainMenu());
    }

    // Same scene switch the teammate's ScoreBoard used
    private void GoToMainMenu()
    {
        GlobalGameEvents.Instance.SceneSwitchSceneRequest(GameScenes.MainMenu, GameScenes.Score);
    }
}
