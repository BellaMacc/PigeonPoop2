using UnityEngine;

using UnityEngine.Video;

public enum VideoType
{
    BESTIE,
    CHUD,
    QUEEN,
    UNC
}

public class EndVideoManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private VideoPlayer videoPlayer;

    [Header("Video Clips")]
    [SerializeField] private VideoClip bestie;
    [SerializeField] private VideoClip chud;
    [SerializeField] private VideoClip queen;
    [SerializeField] private VideoClip unc;

    public void PlayVideo(VideoType videoType)
    {
        VideoClip selectedVideo = videoType switch
        {
            VideoType.BESTIE => bestie,
            VideoType.CHUD => chud,
            VideoType.QUEEN => queen,
            VideoType.UNC => unc,
            _ => null
        };

        if (selectedVideo == null)
        {
            Debug.LogWarning($"No video assigned for {videoType}");
            return;
        }

        videoPlayer.Stop();
        videoPlayer.clip = selectedVideo;
        videoPlayer.Play();
    }
}