using UnityEngine;

public class Coletavel : MonoBehaviour
{
    public Dialogo dialogo; // referência pro sistema de diálogo

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            dialogo.IniciarDialogo(); // chama o diálogo
            
        }
    }
}