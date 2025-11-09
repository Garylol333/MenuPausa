using UnityEngine;
using UnityEngine.UI;


public class SfxPlayer : MonoBehaviour
{
    public AudioSource sfxSource;   
    public AudioClip sfxClip;        
    public Button playButton;        

    void Start()
    {
        playButton.onClick.AddListener(PlaySound);
    }

    // Reproduce el sonido al pulsar el botón
    public void PlaySound()
    {
        sfxSource.PlayOneShot(sfxClip, sfxSource.volume);
    }
}
