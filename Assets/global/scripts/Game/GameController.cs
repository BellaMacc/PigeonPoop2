using UnityEngine;

public class GameController : MonoBehaviour
{
    [SerializeField] CameraManager cameraManager;
    [SerializeField] PlayerMovement playerMovement;
    [SerializeField] GameTimer gameTimer;

    [SerializeField] PigeonData gameData;

    [SerializeField] private float deathDelay = 5f;

    private void OnEnable()
    {
        GlobalGameEvents.OnDeathCall += HandleDeath;
    }
    public void StartGame()
    {
        cameraManager.EnableInput(true);
        playerMovement.EnableMovement(true);
        gameTimer.StartTimer();
    }

    public void PauseGame()
    {
        cameraManager.EnableInput(false);
        playerMovement.EnableMovement(false);
        gameTimer.PauseTimer();
    }

    public void ResumeGame()
    {
        cameraManager.EnableInput(true);
        playerMovement.EnableMovement(true);
        gameTimer.ResumeTimer();    
    }


    private async void HandleDeath(BoundaryType type)
    {
        PauseGame();
        // Wait X seconds
        await Awaitable.WaitForSecondsAsync(deathDelay);

        // Do something after the delay
        Debug.Log("Death sequence finished!");

        GlobalGameEvents.Instance.SceneSwitchSceneRequest(GameScenes.MainMenu, GameScenes.Game);

    }

    public async void HandleEndGame()
    {
        PauseGame();

        float score = gameData.GetScore();
        GlobalGameEvents.Instance.SaveFinalScore(score);
        await Awaitable.WaitForSecondsAsync(1f);

        GlobalGameEvents.Instance.SceneSwitchSceneRequest(GameScenes.Score, GameScenes.Game);
    }
}
