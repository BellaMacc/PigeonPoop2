using UnityEngine;

public class EndScreen_UI : MonoBehaviour
{
    [SerializeField] EndVideoManager videoManager;
    [SerializeField] GameObject canvasRoot;

    private void OnEnable()
    {
        canvasRoot.SetActive(false);

    }
    public void PlayEndScreen(VideoType type)
    {
        canvasRoot.SetActive(true);
        videoManager.PlayVideo(type);
    }
}
