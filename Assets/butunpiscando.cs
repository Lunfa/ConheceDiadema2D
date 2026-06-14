using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class BotaoPiscando : MonoBehaviour
{
    public Image imagemBotao;
    public string nomeCena;

    public float velocidadePisca = 0.1f;
    public int quantidadePiscadas = 6;

    public AudioSource audioSource;
    public AudioClip clickSound;

    public void Clicar()
    {
        StartCoroutine(Piscar());
    }

    IEnumerator Piscar()
    {
        audioSource.PlayOneShot(clickSound);

        for (int i = 0; i < quantidadePiscadas; i++)
        {
            imagemBotao.enabled = false;
            yield return new WaitForSeconds(velocidadePisca);

            imagemBotao.enabled = true;
            yield return new WaitForSeconds(velocidadePisca);
        }

        SceneManager.LoadScene(nomeCena);
    }
}