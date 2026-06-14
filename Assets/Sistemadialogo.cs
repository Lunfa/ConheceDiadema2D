using System.Collections;
using UnityEngine;
using TMPro;

public class SistemaDialogo : MonoBehaviour
{
    public TextMeshProUGUI textoUI;

    public string[] dialogos;
    private int index = 0;

    public float velocidadeTexto = 0.05f;

    private bool escrevendo = false;
    private bool textoCompleto = false;

    void Start()
    {
        StartCoroutine(Escrever());
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (escrevendo)
            {
                StopAllCoroutines();
                textoUI.text = dialogos[index];
                escrevendo = false;
                textoCompleto = true;
            }
            else
            {
                ProximoDialogo();
            }
        }
    }

    IEnumerator Escrever()
    {
        escrevendo = true;
        textoCompleto = false;
        textoUI.text = "";

        foreach (char letra in dialogos[index])
        {
            textoUI.text += letra;
            yield return new WaitForSeconds(velocidadeTexto);
        }

        escrevendo = false;
        textoCompleto = true;
    }

    void ProximoDialogo()
    {
        if (index < dialogos.Length - 1)
        {
            index++;
            StartCoroutine(Escrever());
        }
        else
        {
            gameObject.SetActive(false); // fecha o diálogo
        }
    }
}