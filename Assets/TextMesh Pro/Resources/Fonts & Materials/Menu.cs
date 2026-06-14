using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class Menu : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip clickSound;

    public Image fadeImage;

    public void Jogar()
    {
        StartCoroutine(FadeJogar());
    }

    IEnumerator FadeJogar()
    {
        // toca o som
        audioSource.PlayOneShot(clickSound);

        Color cor = fadeImage.color;

        // fade
        while (cor.a < 1)
        {
            cor.a += Time.deltaTime * 2f;
            fadeImage.color = cor;

            yield return null;
        }

        SceneManager.LoadScene("Cena1 Diadema");
    }

    public void Tutorial()
    {
        SceneManager.LoadScene("Tutorial");
    }

    public void Creditos()
    {
        SceneManager.LoadScene("Créditos");
    }

    public void VoltarMenu()
    {
        SceneManager.LoadScene("MenuInicial");
    }

    public void Sair()
    {
        Application.Quit();
    }
}