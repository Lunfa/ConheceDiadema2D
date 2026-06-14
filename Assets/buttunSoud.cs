using UnityEngine;

public class ButtonSound : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip clickSound;

    public void PlaySound()
    {
        Debug.Log("CLICOU!");

        audioSource.PlayOneShot(clickSound);
    }
}