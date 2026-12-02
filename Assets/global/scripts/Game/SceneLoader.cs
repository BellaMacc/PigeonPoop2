using System;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    private bool isTransitioning;

    [Header("Scene References")]
    [SerializeField] private string mainMenu;
    [SerializeField] private string gameScene;
    [SerializeField] private string gameExplainScene;
    [SerializeField] private string scoreScene;

    // -------------------------
    // SHORTCUTS
    // -------------------------

    public Task LoadMainMenu() => LoadScene(mainMenu, true);
    public Task LoadGame() => LoadScene(gameScene, true);
    public Task LoadExplain() => LoadScene(gameExplainScene, true); 
    public Task LoadScore() => LoadScene(scoreScene, true);

    public Task UnloadMainMenu() => UnloadScene(mainMenu);
    public Task UnloadGame() => UnloadScene(gameScene);
    public Task UnloadExplain() => UnloadScene(gameExplainScene);
    public Task UnloadScore() => UnloadScene(scoreScene);

    // -------------------------
    // LOAD SCENE
    // -------------------------

    public async Task LoadScene(
        string scenePath,
        bool setActiveScene = false)
    {
        if (isTransitioning)
        {
            Debug.LogWarning("Scene transition already in progress!");
            return;
        }

        isTransitioning = true;

        try
        {
            Scene scene = GetScene(scenePath);

            if (!scene.isLoaded)
            {
                AsyncOperation operation =
                    SceneManager.LoadSceneAsync(
                        scenePath,
                        LoadSceneMode.Additive
                    );

                if (operation == null)
                    throw new Exception($"Failed to load scene: {scenePath}");

                await AwaitOperation(operation);

                scene = GetScene(scenePath);
            }

            if (setActiveScene && scene.isLoaded)
                SceneManager.SetActiveScene(scene);
        }
        finally
        {
            isTransitioning = false;
        }
    }

    // -------------------------
    // UNLOAD SCENE
    // -------------------------

    public async Task UnloadScene(string scenePath)
    {
        if (isTransitioning)
        {
            Debug.LogWarning("Scene transition already in progress!");
            return;
        }

        isTransitioning = true;

        try
        {
            Scene scene = GetScene(scenePath);

            if (!scene.IsValid() || !scene.isLoaded)
            {
                Debug.LogWarning($"Scene is not loaded: {scenePath}");
                return;
            }

            // Find another loaded scene to become active
            if (SceneManager.GetActiveScene() == scene)
            {
                Scene replacementScene = default;

                for (int i = 0; i < SceneManager.sceneCount; i++)
                {
                    Scene candidate = SceneManager.GetSceneAt(i);

                    if (candidate.isLoaded && candidate != scene)
                    {
                        replacementScene = candidate;
                        break;
                    }
                }

                if (!replacementScene.IsValid())
                {
                    Debug.LogError(
                        "Cannot unload the only loaded scene. " +
                        "Load another scene first."
                    );
                    return;
                }

                SceneManager.SetActiveScene(replacementScene);
            }

            AsyncOperation operation =
                SceneManager.UnloadSceneAsync(scene);

            if (operation != null)
                await AwaitOperation(operation);
        }
        finally
        {
            isTransitioning = false;
        }
    }

    // -------------------------
    // REPLACE SCENE
    // -------------------------

    public async Task ReplaceScene(
        string sceneToUnload,
        string sceneToLoad)
    {
        if (isTransitioning)
        {
            Debug.LogWarning("Scene transition already in progress!");
            return;
        }

        isTransitioning = true;

        try
        {
            // Load new scene first
            Scene newScene = GetScene(sceneToLoad);

            if (!newScene.isLoaded)
            {
                AsyncOperation loadOperation =
                    SceneManager.LoadSceneAsync(
                        sceneToLoad,
                        LoadSceneMode.Additive
                    );

                if (loadOperation == null)
                    throw new Exception($"Failed to load: {sceneToLoad}");

                await AwaitOperation(loadOperation);

                newScene = GetScene(sceneToLoad);
            }

            // Make new scene active
            if (newScene.isLoaded)
                SceneManager.SetActiveScene(newScene);

            // Now unload old scene
            Scene oldScene = GetScene(sceneToUnload);

            if (oldScene.IsValid() && oldScene.isLoaded)
            {
                AsyncOperation unloadOperation =
                    SceneManager.UnloadSceneAsync(oldScene);

                if (unloadOperation != null)
                    await AwaitOperation(unloadOperation);
            }
        }
        finally
        {
            isTransitioning = false;
        }
    }

    // -------------------------
    // HELPERS
    // -------------------------

    private Scene GetScene(string sceneReference)
    {
        // Try full scene path first
        Scene scene = SceneManager.GetSceneByPath(sceneReference);

        // Fall back to scene name
        if (!scene.IsValid())
            scene = SceneManager.GetSceneByName(sceneReference);

        return scene;
    }

    private Task AwaitOperation(AsyncOperation operation)
    {
        var completion = new TaskCompletionSource<bool>();

        operation.completed +=
            _ => completion.TrySetResult(true);

        if (operation.isDone)
            completion.TrySetResult(true);

        return completion.Task;
    }
}