using UnityEngine;
using UnityEngine.UI;

public class SomBotao : MonoBehaviour
{
    private Button botao;
    private AudioSource audioSource;

    void Start()
    {
        botao = GetComponent<Button>();
        audioSource = GetComponent<AudioSource>();

        botao.onClick.AddListener(TocarSom);
    }

    void TocarSom()
    {
        audioSource.Play();
    }
}