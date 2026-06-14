using UnityEngine;

public class PergaminhoDialogo : MonoBehaviour
{
    [Header("Dialogo")]
    public GameObject painelDialogo;

    [Header("Player")]
    public GameObject player;

    private bool jogadorPerto = false;

    void Update()
    {
        // Apertar E
        if (jogadorPerto && Input.GetKeyDown(KeyCode.E))
        {
            AbrirDialogo();
        }
    }

    // Clique do mouse
    private void OnMouseDown()
    {
        if (jogadorPerto)
        {
            AbrirDialogo();
        }
    }

    void AbrirDialogo()
    {
        painelDialogo.SetActive(true);

        // trava o player
        player.GetComponent<Moviemntodojogador>().enabled = false;
    }

    public void FecharDialogo()
    {
        painelDialogo.SetActive(false);

        // destrava o player
        player.GetComponent<Moviemntodojogador>().enabled = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            jogadorPerto = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            jogadorPerto = false;
        }
    }
}