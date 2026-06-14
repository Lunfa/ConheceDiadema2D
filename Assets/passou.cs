using UnityEngine;

public class MostrarFrase : MonoBehaviour
{
    public GameObject textoAviso;

    private void Start()
    {
        textoAviso.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            textoAviso.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            textoAviso.SetActive(false);
        }
    }
}