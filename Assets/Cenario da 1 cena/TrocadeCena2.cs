using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class TrocaCena : MonoBehaviour

{[Header("Configuração")]
public bool precisaPularNoBuraco = true;
    
    [Header("Cena")]
    public string nomeDaCena;

    [Header("Sprite Assustado")]
    public Sprite spriteAssustado;
    [Header("Transição")]
     public RectTransform circuloPreto;

    private bool ativado = false;

    private void OnTriggerEnter2D(Collider2D other)
{
    if (ativado) return;

    if (other.CompareTag("Player"))
    {
        if (precisaPularNoBuraco)
        {
            Rigidbody2D rb = other.GetComponent<Rigidbody2D>();

            if (rb == null || rb.linearVelocity.y >= -0.1f)
                return;
        }

        ativado = true;
        StartCoroutine(AnimacaoBuraco(other.gameObject));
    }
}

    IEnumerator AnimacaoBuraco(GameObject player)
    {Moviemntodojogador.podeMover = false;

    

    Rigidbody2D rb = player.GetComponent<Rigidbody2D>();

    if (rb != null)
    {
        rb.linearVelocity = Vector2.zero;
    }
     


        // Desliga a animação Idle
        IdleSimples idle = player.GetComponent<IdleSimples>();

        if (idle != null)
        {
            idle.enabled = false;
        }

        // Troca para sprite assustado
        SpriteRenderer sr = player.GetComponent<SpriteRenderer>();

        if (sr != null && spriteAssustado != null)
        {
            sr.sprite = spriteAssustado;
        }

        // Espera um pouco para mostrar o susto
        yield return new WaitForSeconds(1f);

        // Encolhe o personagem
        Vector3 tamanhoInicial = player.transform.localScale;
        Vector3 tamanhoFinal = Vector3.zero;

        float tempo = 0f;
        float duracao = 0.8f;

        while (tempo < duracao)
        {
            tempo += Time.deltaTime;

            player.transform.localScale =
                Vector3.Lerp(tamanhoInicial, tamanhoFinal, tempo / duracao);

            yield return null;
        }

        // Cresce o círculo
       

float tempoCirculo = 0f;
float duracaoCirculo = 1f;

while (tempoCirculo < duracaoCirculo)
{
    tempoCirculo += Time.deltaTime;

    circuloPreto.localScale =
        Vector3.Lerp(
            Vector3.zero,
            new Vector3(20f, 20f, 1f),
            tempoCirculo / duracaoCirculo
        );

    yield return null;
}
SceneManager.LoadScene(nomeDaCena);
    }
}