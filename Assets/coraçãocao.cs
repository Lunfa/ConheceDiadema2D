using UnityEngine;

public class CachorroAmor : MonoBehaviour
{
    public GameObject cabecaCoracao;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            cabecaCoracao.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            cabecaCoracao.SetActive(false);
        }
    }
}