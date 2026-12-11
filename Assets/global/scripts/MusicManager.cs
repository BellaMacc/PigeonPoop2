
using UnityEngine;
using UnityEngine.UI;

public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance { get; private set; }

    [Header("References")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private Slider volumeSlider;

    [Header("Music")]
    [SerializeField] private AudioClip[] musicTracks;
    [SerializeField] private int startingTrack = 0;

    [Header("Settings")]
    [SerializeField, Range(0f, 1f)]
    private float startingVolume = 0.5f;

    private int currentTrack = -1;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        audioSource.loop = true;
        audioSource.volume = startingVolume;
    }

    private void Start()
    {
        if (volumeSlider != null)
        {
            volumeSlider.SetValueWithoutNotify(audioSource.volume);
            volumeSlider.onValueChanged.AddListener(SetVolume);
        }

        PlayTrack(startingTrack);
    }

    public void PlayTrack(int trackIndex)
    {
        if (trackIndex < 0 || trackIndex >= musicTracks.Length)
            return;

        if (musicTracks[trackIndex] == null)
            return;

        currentTrack = trackIndex;

        audioSource.Stop();
        audioSource.clip = musicTracks[currentTrack];
        audioSource.Play();
    }

    public void PauseMusic()
    {
        audioSource.Pause();
    }

    public void ResumeMusic()
    {
        audioSource.UnPause();
    }

    public void ToggleMusic()
    {
        if (audioSource.isPlaying)
            PauseMusic();
        else
            ResumeMusic();
    }

    public void StopMusic()
    {
        audioSource.Stop();
    }

    public void SetVolume(float volume)
    {
        audioSource.volume = volume;
    }

    public void NextTrack()
    {
        if (musicTracks.Length == 0) return;

        PlayTrack((currentTrack + 1) % musicTracks.Length);
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            if (volumeSlider != null)
                volumeSlider.onValueChanged.RemoveListener(SetVolume);

            Instance = null;
        }
    }
}