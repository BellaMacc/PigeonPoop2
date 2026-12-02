using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CoreGameController : MonoBehaviour
{
    [SerializeField] SceneLoader sceneLoader;
    [SerializeField] GameObject loadingScreen;

  
    private void Awake()
    {
        InitializeGame();
    }

    private void OnEnable()
    {
        GlobalGameEvents.RequestSceneChange += HandleSceneChange;
    }

    private void OnDisable()
    {
        GlobalGameEvents.RequestSceneChange -= HandleSceneChange;
    }

    public async void InitializeGame()
    {
        await sceneLoader.LoadMainMenu();
        loadingScreen.SetActive(false);

    }

    public async void HandleSceneChange(GameScenes scene)
    {
        loadingScreen.SetActive(true);
        switch (scene)
        {
            case GameScenes.Game:
                await sceneLoader.UnloadMainMenu();
                await sceneLoader.LoadGame();
                break;
            case GameScenes.MainMenu:
                await sceneLoader.LoadMainMenu();
                break;
        }

        loadingScreen.SetActive(false);
    }

}

public enum GameScenes
{
    MainMenu,
    GameExplain,
    Game,
    
}