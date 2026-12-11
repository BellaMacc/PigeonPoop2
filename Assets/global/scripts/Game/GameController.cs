using UnityEngine;

public class GameController : MonoBehaviour
{
    [SerializeField] CameraManager cameraManager;
    [SerializeField] PlayerMovement playerMovement;
    [SerializeField] GameTimer gameTimer;

    [SerializeField] EndScreen_UI endUI;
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
       //MusicManager.Instance.PlayTrack(0);
    }

    public void PauseGame()
    {
        cameraManager.EnableInput(false);
        playerMovement.EnableMovement(false);
        gameTimer.PauseTimer();
        MusicManager.Instance.PauseMusic();
    }

    public void ResumeGame()
    {
        cameraManager.EnableInput(true);
        playerMovement.EnableMovement(true);
        gameTimer.ResumeTimer();
        MusicManager.Instance.ResumeMusic();
    }


    private  void HandleDeath(BoundaryType type)
    {
        MusicManager.Instance.StopMusic();
        PauseGame();
       
    
    // Wait X seconds
    //await Awaitable.WaitForSecondsAsync(deathDelay);

    // Do something after the delay
    Debug.Log("Death sequence finished!");

        //GlobalGameEvents.Instance.SceneSwitchSceneRequest(GameScenes.MainMenu, GameScenes.Game);

    }

    public async void HandleEndGame()
    {
        MusicManager.Instance.StopMusic();
        PauseGame();


        VideoType videoType = VideoType.CHUD;
        float score = gameData.GetScore();

        if(score <= 300)
        {
            videoType = VideoType.CHUD;
        }
        else if(score <= 1000){
            videoType = VideoType.UNC;
        }
        else if (score <= 3000)
        {
            videoType = VideoType.BESTIE;
        }
        else
        {
            videoType = VideoType.QUEEN;
        }

        endUI.PlayEndScreen(videoType);
        
        GlobalGameEvents.Instance.SaveFinalScore(score);
        await Awaitable.WaitForSecondsAsync(8f);


        GlobalGameEvents.Instance.SceneSwitchSceneRequest(GameScenes.Score, GameScenes.Game);
    }
}
