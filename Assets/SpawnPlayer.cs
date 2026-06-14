using UnityEngine;

public class SpawnPlayer : MonoBehaviour
{
    void Start()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if (player != null)
        {
            // Posição do spawn
            player.transform.position = transform.position;

            // Tamanho normal
            float direcao = Mathf.Sign(player.transform.localScale.x);
            player.transform.localScale = new Vector3(direcao, 1, 1);

            // Reativa a animação Idle
            IdleSimples idle = player.GetComponent<IdleSimples>();

            if (idle != null)
            {
                idle.enabled = true;

                // Volta para o sprite normal
                SpriteRenderer sr = player.GetComponent<SpriteRenderer>();

                if (sr != null)
                {
                    sr.sprite = idle.sprite1;
                }
            }
        }
    }
}