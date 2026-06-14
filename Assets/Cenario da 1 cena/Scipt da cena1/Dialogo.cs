using UnityEngine;
using TMPro;
using System.Collections;

public class Dialogo : MonoBehaviour
{
    public GameObject painelTexto;
    public TextMeshProUGUI textoUI;

    public GameObject painelPergunta;
    public GameObject[] botoes;

    public float velocidadeTexto = 0.02f;

    public int respostaCorreta = 0;
    public int bigodes = 0;

    private int paginaAtual = 0;
    private bool escrevendo = false;

    public string[] paginas = new string[]
    {
        "Desde o início, o processo de ocupação de Diadema teve um fator fundamental: sua localização geográfica entre o litoral (Vila de São Vicente) e o planalto (Vila de São Paulo de Piratininga).",

        "Foi a existência de uma via de ligação entre São Bernardo do Campo e Santo Amaro que proporcionou a chegada de uns poucos moradores ainda no século XVIII.",

        "As avenidas Antônio Piranga e Piraporinha se originaram desses caminhos primitivos."
    };

    public void IniciarDialogo()
    {
        painelTexto.SetActive(true);
        painelPergunta.SetActive(false);

        paginaAtual = 0;
        StartCoroutine(EscreverTexto());
    }

    void Update()
    {
        if (!painelTexto.activeSelf) return;

        // AVANÇAR →
        if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            if (escrevendo)
            {
                // termina o texto na hora
                StopAllCoroutines();
                textoUI.text = paginas[paginaAtual];
                escrevendo = false;
            }
            else
            {
                ProximaPagina();
            }
        }

        // VOLTAR ←
        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            if (!escrevendo)
            {
                VoltarPagina();
            }
        }
    }

    IEnumerator EscreverTexto()
    {
        escrevendo = true;
        textoUI.text = "";

        foreach (char letra in paginas[paginaAtual])
        {
            textoUI.text += letra;
            yield return new WaitForSeconds(velocidadeTexto);
        }

        escrevendo = false;
    }

    public void ProximaPagina()
    {
        if (paginaAtual < paginas.Length - 1)
        {
            paginaAtual++;
            StopAllCoroutines();
            StartCoroutine(EscreverTexto());
        }
        else
        {
            MostrarPergunta();
        }
    }

    public void VoltarPagina()
    {
        if (paginaAtual > 0)
        {
            paginaAtual--;
            StopAllCoroutines();
            StartCoroutine(EscreverTexto());
        }
    }

    void MostrarPergunta()
{
    painelTexto.SetActive(false); 

    painelPergunta.SetActive(true);

    foreach (GameObject botao in botoes)
    {
        botao.SetActive(true);
    }
}

    public void Responder(int index)
    {
        if (index == respostaCorreta)
        {
            Debug.Log("Acertou!");
            bigodes++;

            painelTexto.SetActive(false);
            painelPergunta.SetActive(false);
        }
        else
        {
            Debug.Log("Errou! Tente novamente");
        }
    }
}