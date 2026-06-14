using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;

public class PergaminhoSistema : MonoBehaviour
{
    
    [Header("UI")]
    public GameObject painel;
    public TextMeshProUGUI textoUI;
     public GameObject avisoE;

    public Button botaoContinuar;
    public Button botaoVoltar;

    public Button respostaA;
    public Button respostaB;

    [Header("Player")]
    public Moviemntodojogador movimentoPlayer;

    [Header("TEXTOS")]
    [TextArea(2, 10)]
    public string[] textosInformacao;

    [Header("PERGUNTAS")]
    public string[] perguntas;

    public string[] alternativaA;
    public string[] alternativaB;

    [Header("RESPOSTAS CORRETAS")]
    // false = A correta
    // true = B correta
    public bool[] respostaCorretaB;

    private bool jogadorPerto = false;

    private int etapa = 0;

    private bool dialogoAberto = false;

    private bool ehPerguntaAtual = false;
void Start()
{
    painel.SetActive(false);

    if (avisoE != null)
    {
        avisoE.SetActive(false);
    }
}
    void Update()
    {
        
        // Abrir com tecla E
        if (jogadorPerto && !dialogoAberto && Input.GetKeyDown(KeyCode.E))
        {
            AbrirPergaminho();
        }

        // SETA DIREITA
        if (dialogoAberto && !ehPerguntaAtual && Input.GetKeyDown(KeyCode.RightArrow))
        {
            ProximaEtapa();
        }

        // SETA ESQUERDA
        if (dialogoAberto && !ehPerguntaAtual && Input.GetKeyDown(KeyCode.LeftArrow))
        {
            VoltarEtapa();
        }

        // trava player
        if (dialogoAberto)
        {
            Rigidbody2D rb = movimentoPlayer.GetComponent<Rigidbody2D>();

            if (rb != null)
            {
                rb.linearVelocity = Vector2.zero;
            }
        }
    }

    private void OnMouseDown()
    {
        if (jogadorPerto && !dialogoAberto)
        {
            AbrirPergaminho();
        }
    }

    void AbrirPergaminho()
    {
        if (avisoE != null)
{
    avisoE.SetActive(false);
}
        dialogoAberto = true;

        painel.SetActive(true);

        Moviemntodojogador.podeMover = false;
        
        Debug.Log("Movimento desativado: " + movimentoPlayer.enabled);

        Rigidbody2D rb = movimentoPlayer.GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
        }

        etapa = 0;

        MostrarEtapa();
    }

    void MostrarEtapa()
    {
        StopAllCoroutines();

        ehPerguntaAtual = false;

        respostaA.gameObject.SetActive(false);
        respostaB.gameObject.SetActive(false);

        botaoContinuar.gameObject.SetActive(false);
        botaoVoltar.gameObject.SetActive(false);

        // =========================
        // INFORMAÇÕES
        // =========================

        if (etapa < textosInformacao.Length)
        {
            StartCoroutine(DigitarTexto(textosInformacao[etapa]));

            botaoContinuar.gameObject.SetActive(true);

            if (etapa > 0)
            {
                botaoVoltar.gameObject.SetActive(true);
            }
        }

        // =========================
        // PERGUNTAS
        // =========================

        else
        {
            int indicePergunta = etapa - textosInformacao.Length;

            if (indicePergunta < perguntas.Length)
            {
                ehPerguntaAtual = true;

                textoUI.text = perguntas[indicePergunta];

                respostaA.gameObject.SetActive(true);
                respostaB.gameObject.SetActive(true);

                respostaA.GetComponentInChildren<TextMeshProUGUI>().text =
                    alternativaA[indicePergunta];

                respostaB.GetComponentInChildren<TextMeshProUGUI>().text =
                    alternativaB[indicePergunta];

                botaoVoltar.gameObject.SetActive(false);
            }
            else
            {
                FecharPergaminho();
            }
        }
    }

    IEnumerator DigitarTexto(string texto)
    {
        textoUI.text = "";

        foreach (char letra in texto)
        {
            textoUI.text += letra;

            yield return new WaitForSeconds(0.02f);
        }
    }

    public void ProximaEtapa()
    {
        etapa++;

        MostrarEtapa();
    }

    public void VoltarEtapa()
    {
        etapa--;

        if (etapa < 0)
        {
            etapa = 0;
        }

        MostrarEtapa();
    }

    // =========================
    // RESPOSTA A
    // =========================

    public void RespostaA()
    {
        int indicePergunta = etapa - textosInformacao.Length;

        bool correta = !respostaCorretaB[indicePergunta];

        if (correta)
        {
            etapa++;

            MostrarEtapa();
        }
        else
        {
            textoUI.text = "Resposta errada. Tente novamente.";
        }
    }

    // =========================
    // RESPOSTA B
    // =========================

    public void RespostaB()
    {
        int indicePergunta = etapa - textosInformacao.Length;

        bool correta = respostaCorretaB[indicePergunta];

        if (correta)
        {
            etapa++;

            MostrarEtapa();
        }
        else
        {
            textoUI.text = "Resposta errada. Tente novamente.";
        }
    }

    void FecharPergaminho()
    {
        avisoE.SetActive(false);
        painel.SetActive(false);

        Moviemntodojogador.podeMover = true;

        dialogoAberto = false;
    }

    private void OnTriggerEnter2D(Collider2D other)
{
    if (other.CompareTag("Player"))
    {
        jogadorPerto = true;

        if (!dialogoAberto && avisoE != null)
        {
            avisoE.SetActive(true);
        }
    }
}

   private void OnTriggerExit2D(Collider2D other)
{
    if (other.CompareTag("Player"))
    {
        jogadorPerto = false;

        if (avisoE != null)
        {
            avisoE.SetActive(false);
        }
    }
}
}