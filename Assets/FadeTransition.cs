using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class FadeSimples : MonoBehaviour
{
    public Image fadeImage;

    public AudioSource audioSource;
    public AudioClip clickSound;

    public void Jogar()
    {
        StartCoroutine(Fade());
    }

    IEnumerator Fade()
    {
        // toca o som
        audioSource.PlayOneShot(clickSound);

        // espera um pouquinho pro som começar
        yield return new WaitForSeconds(0.2f);

        Color cor = fadeImage.color;

        while (cor.a < 1)
        {
            cor.a += Time.deltaTime * 2f;
            fadeImage.color = cor;

            yield return null;
        }

        SceneManager.LoadScene("Cena1 Diadema");
    }
}