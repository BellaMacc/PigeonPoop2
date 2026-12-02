using UnityEngine;
using UnityEngine.Video;

public class ExplainVideoController : MonoBehaviour
{

    [SerializeField] private VideoPlayer videoPlayer;

    private void OnEnable()
    {
        videoPlayer.loopPointReached += OnVideoFinished;
    }

    private void OnDisable()
    {
        videoPlayer.loopPointReached -= OnVideoFinished;
    }

    private void OnVideoFinished(VideoPlayer player)
    {
        GlobalGameEvents.Instance.SendSceneRequest(GameScenes.Game);
    }
}

