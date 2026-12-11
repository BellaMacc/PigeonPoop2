using System;
using UnityEngine;

public class GlobalGameEvents : MonoBehaviour
{
    public static GlobalGameEvents Instance { get; private set; }

    public static event Action<GameScenes> RequestSceneChange;

    public static event Action<GameScenes, GameScenes> RequestSceneSwitch;

    public static event Action<BoundaryType> OnDeathCall;

    public static event Action<float> OnSaveFinalScore;


    bool hasDied = false;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        hasDied = false;
    }

    public void SendSceneRequest(GameScenes gameScenes)
    {
        if (gameScenes == GameScenes.Game)
        {
            hasDied = false;
        }
        RequestSceneChange?.Invoke(gameScenes);
    }

    public void SceneSwitchSceneRequest(GameScenes newScene, GameScenes oldScene)
    {
        if (newScene == GameScenes.Game)
        {
            hasDied = false;
        }
        RequestSceneSwitch?.Invoke(newScene, oldScene);

        
    }

    public void AnnounceDeath(BoundaryType deathType)
    {
        if (!hasDied)
        {
            hasDied = true;
            OnDeathCall?.Invoke(deathType);
        }
       
    }

    public void SaveFinalScore(float score)
    {
        OnSaveFinalScore?.Invoke(score);
    }
}


