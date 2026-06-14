using UnityEngine;
using TMPro;
using System.Collections;
using JetBrains.Annotations;

public class Dialogoo : MonoBehaviour
{
    [Header("UI")]
    public GameObject painelTexto;
    public TextMeshProUGUI textoUI;

    [Header("Player")]
    public GameObject player; 

    [Header("Config")]
    public float velocidadeTexto = 0.02f;

    private int paginaAtual = 0;
    private bool escrevendo = false;
    private bool dialogoAtivo = false;

    [TextArea(3, 6)]
    public string[] paginas = new string[]
    {
        "BIGODE:Olá Diademenses, Sejam Bem-vindo(as) ao primeiro jogo 2D de quiz de Diadema.",

        "Este jogo foi criado com intuito de ensinar mais sobre Diadema e agregar para valorização cultural da cidade.",
        "Fiquem atentos aos pergaminhos e as descrições que eles possuem pois ao final das informações terá perguntas.", 

        " Vai lá e prove que você é bigode raiz que conheçe Diadema!.",

        "Tenha uma ótima experiência de jogo. Ah! Bigodinhos, cuidado com os buracos viu."
    };

    void Start()
    {
        IniciarDialogo();
    }

   public void Update()
    {
        if (!dialogoAtivo) return;

        // AVANÇAR →
        if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            if (escrevendo)
            {
                StopAllCoroutines();
                textoUI.text = paginas[paginaAtual];
                escrevendo = false;
            }
            else
            {
                 ProximaPagina();
            }
        }

        
        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            if (!escrevendo)
            {
                VoltarPagina();
            }
        }

        // FECHAR ENTER
        if (Input.GetKeyDown(KeyCode.Return))
        {
            FecharDialogo();
        }
    }

    public void IniciarDialogo()
    {
        painelTexto.SetActive(true);

        dialogoAtivo = true;
        paginaAtual = 0;

        // trava o player
       if (player != null)
{
    player.GetComponent<Moviemntodojogador>().enabled = false;
}

        StopAllCoroutines();
        StartCoroutine(EscreverTexto());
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

    public void FecharDialogo()

    {
        dialogoAtivo = false;
        StopAllCoroutines();

        painelTexto.SetActive(false);
        textoUI.text ="";

        // libera o player
        if (player != null)
{
    player.GetComponent<Moviemntodojogador>().enabled = true;
}
}
}