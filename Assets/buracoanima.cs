using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class BuracoFinal : MonoBehaviour
{
    public string proximaCena;
    public Sprite spriteAssustado;

    bool ativado = false;

    private void OnTriggerEnter2D(Collider2D other)
{
    Debug.Log("OBJETO QUE ENTROU: " + other.name);

    if (other.CompareTag("Player") && !ativado)
    {
        Debug.Log("PLAYER ENTROU NO BURACO");

        ativado = true;
        StartCoroutine(Cair(other.gameObject));
    }
}

    IEnumerator Cair(GameObject player)
    {
        SpriteRenderer sr = player.GetComponent<SpriteRenderer>();

        if (sr != null && spriteAssustado != null)
        {
            sr.sprite = spriteAssustado;
        }

        yield return new WaitForSeconds(2f);

        SceneManager.LoadScene(proximaCena);
    }
}