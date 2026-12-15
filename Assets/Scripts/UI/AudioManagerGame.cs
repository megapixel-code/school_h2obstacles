using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class AudioManagerGame : MonoBehaviour
{
    [Header("---------- Audio Source ----------")]
    [SerializeField] AudioSource musicSource;
    [SerializeField] AudioSource SFXSource;
    [SerializeField] AudioSource SFXLoopSource;

    [Header("---------- Audio Clip ----------")]
    public AudioClip background;
    public AudioClip ice_transformation;
    public AudioClip water_transformation;
    public AudioClip steam_transformation;
    public AudioClip wall_hit;
    public AudioClip game_over;
    public AudioClip select;
    public AudioClip solidification;
    public AudioClip fusion;
    public AudioClip sublimation;
    public AudioClip evaporation;
    public AudioClip condensation;
    public AudioClip condensation_solide;

    private void Start()
    {
        musicSource.clip = background;
        musicSource.Play();
    }

    public void PlayMusic(AudioClip clip)
    {
        musicSource.PlayOneShot(clip);
    }

    public void StopMusic()
    {
        musicSource.Stop();
    }

    public void PlaySFX(AudioClip clip)
    {
        SFXSource.PlayOneShot(clip);
    }

    public void PlaySFXLoop(AudioClip clip)
    {
        SFXLoopSource.PlayOneShot(clip);
    }

    public void StopSFX()
    {
        SFXSource.Stop();
    }
}