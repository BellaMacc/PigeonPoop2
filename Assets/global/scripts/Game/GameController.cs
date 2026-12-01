using UnityEngine;

public class GameController : MonoBehaviour
{
    [SerializeField] CameraManager cameraManager;
    [SerializeField] PlayerMovement playerMovement;
    [SerializeField] GameTimer gameTimer;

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
}

public enum GameState
{
    menu,
    pregame,
    ingame,
    postgame
}