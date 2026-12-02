using UnityEngine;

public class MusicPlayer : MonoBehaviour
{
    public void PlayPoopSound()
    {
        
        SoundFXManager.PlaySound3D(SoundType.POOP, transform);
    }

    public void PlayFlapSound()
    {
        SoundFXManager.PlaySound3D(SoundType.FLAP, transform);
    }
}
