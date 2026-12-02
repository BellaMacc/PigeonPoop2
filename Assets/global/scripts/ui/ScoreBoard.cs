using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Utilities;

public class ScoreBoard : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI firstPlaceText;
    [SerializeField] TextMeshProUGUI secondPlaceText;
    [SerializeField] TextMeshProUGUI thirdPlaceText;

    [SerializeField] TextMeshProUGUI playerScore;

    private void OnEnable()
    {
        InputSystem.onAnyButtonPress.CallOnce(OnAnyButtonPressed);
    }

    private void OnAnyButtonPressed(InputControl control)
    {
        Debug.Log("Input: " + control.name);

        DoSomething();
    }

    private void DoSomething()
    {
        GlobalGameEvents.Instance.SceneSwitchSceneRequest(GameScenes.MainMenu, GameScenes.Score);
    }

private void Awake()
    {
        float[] topScores = ScoreManager.Instance.GetTopScores();
        firstPlaceText.text = "$ " + topScores[0].ToString();
        secondPlaceText.text = "$ " +  topScores[1].ToString(); 
        thirdPlaceText.text = "$ " + topScores[2].ToString();

        playerScore.text = "$ " + ScoreManager.Instance.GetLatestScore().ToString();


    }
}
