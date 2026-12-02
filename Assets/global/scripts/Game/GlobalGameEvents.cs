using System;
using UnityEngine;

public class GlobalGameEvents : MonoBehaviour
{
    public static GlobalGameEvents Instance { get; private set; }

    public static event Action<GameScenes> RequestSceneChange;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void SendSceneRequest(GameScenes gameScenes)
    {
        RequestSceneChange?.Invoke(gameScenes);
    }
}