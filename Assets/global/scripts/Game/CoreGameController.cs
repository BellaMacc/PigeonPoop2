using System.Threading.Tasks;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CoreGameController : MonoBehaviour
{
    [SerializeField] SceneLoader sceneLoader;
    [SerializeField] GameObject loadingScreen;

    [SerializeField] bool initOnAwake = true;
    private void Awake()
    {
        if (initOnAwake)
        {
            InitializeGame();
        }
        else
        {
            loadingScreen.SetActive(false);
        }
        
    }

    private void OnEnable()
    {
        GlobalGameEvents.RequestSceneChange += HandleSceneChange;
        GlobalGameEvents.RequestSceneSwitch+= HandleSceneSwitch;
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
                await sceneLoader.UnloadExplain();
                await sceneLoader.LoadGame();
                break;
            case GameScenes.MainMenu:
                await sceneLoader.LoadMainMenu();
                break;
            case GameScenes.GameExplain:
                await sceneLoader.UnloadMainMenu();
                await sceneLoader.LoadExplain();
                break;

        }

        loadingScreen.SetActive(false);
    }

    public async void HandleSceneSwitch(GameScenes newScene, GameScenes oldScene)
    {
        loadingScreen.SetActive(true);
        switch (oldScene)
        {
            case GameScenes.Game:
                await sceneLoader.UnloadGame();
                break;
            case GameScenes.MainMenu:
                await sceneLoader.UnloadMainMenu();
                break;
            case GameScenes.GameExplain:
                await sceneLoader.UnloadExplain();
                break;
            case GameScenes.Score:
                await sceneLoader.UnloadScore();
                break;
        }

        switch (newScene)
        {
            case GameScenes.Game:
                await sceneLoader.LoadGame();
                break;
            case GameScenes.MainMenu:
                await sceneLoader.LoadMainMenu();
                break;
            case GameScenes.GameExplain:
                await sceneLoader.LoadExplain();
                break;
            case GameScenes.Score:
                await sceneLoader.LoadScore();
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
    Score,
    
}