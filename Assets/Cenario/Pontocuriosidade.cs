using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;

public class PontoCuriosidade : MonoBehaviour
{
    [Header("UI")]
    public GameObject painel;
    public TextMeshProUGUI textoUI;

    public Button botaoSair;
    public Button botaoProximo;
    public Button botaoVoltar;

    public GameObject avisoE;

    [Header("Páginas")]
    [TextArea(3, 10)]
    public string[] paginas;

    [Header("Digitação")]
    public float velocidadeTexto = 0.03f;

    private bool jogadorPerto = false;
    private int paginaAtual = 0;
    private bool painelAberto = false;

    void Start()
    {
        painel.SetActive(false);
        avisoE.SetActive(false);

        botaoSair.onClick.AddListener(FecharPainel);
        botaoProximo.onClick.AddListener(ProximaPagina);
        botaoVoltar.onClick.AddListener(PaginaAnterior);

        AtualizarBotoes();
    }

    void Update()
    {
        // Abrir com tecla E
        if (jogadorPerto && Input.GetKeyDown(KeyCode.E))
        {
            AbrirPainel();
        }

        // Navegar pelas páginas com teclado
        if (painelAberto)
        {
            if (Input.GetKeyDown(KeyCode.RightArrow))
            {
                ProximaPagina();
            }

            if (Input.GetKeyDown(KeyCode.LeftArrow))
            {
                PaginaAnterior();
            }

            // Fechar com ESC
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                FecharPainel();
            }
        }
    }

    // Abrir clicando com mouse
    void OnMouseDown()
    {
        if (jogadorPerto)
        {
            AbrirPainel();
        }
    }

    void AbrirPainel()
    {
        painel.SetActive(true);
        painelAberto = true;

        paginaAtual = 0;

        StopAllCoroutines();
        StartCoroutine(DigitarTexto());

        AtualizarBotoes();
    }

    IEnumerator DigitarTexto()
    {
        textoUI.text = "";

        foreach (char letra in paginas[paginaAtual])
        {
            textoUI.text += letra;
            yield return new WaitForSeconds(velocidadeTexto);
        }
    }

    public void ProximaPagina()
    {
        if (paginaAtual < paginas.Length - 1)
        {
            paginaAtual++;

            StopAllCoroutines();
            StartCoroutine(DigitarTexto());

            AtualizarBotoes();
        }
    }

    public void PaginaAnterior()
    {
        if (paginaAtual > 0)
        {
            paginaAtual--;

            StopAllCoroutines();
            StartCoroutine(DigitarTexto());

            AtualizarBotoes();
        }
    }

    void AtualizarBotoes()
    {
        botaoVoltar.gameObject.SetActive(paginaAtual > 0);

        botaoProximo.gameObject.SetActive(
            paginaAtual < paginas.Length - 1
        );
    }

    public void FecharPainel()
    {
        painel.SetActive(false);
        painelAberto = false;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            jogadorPerto = true;
            avisoE.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            jogadorPerto = false;
            avisoE.SetActive(false);
        }
    }
}