using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerSpawn : MonoBehaviour
{
    private void OnEnable()
    {
        SceneManager.sceneLoaded += QuandoCenaCarregar;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= QuandoCenaCarregar;
    }

    void QuandoCenaCarregar(Scene cena, LoadSceneMode modo)
    {
        // Só executa na cena do bombeiro
        if (cena.name == "Corpo de Bombeiross")
        {
            GameObject spawn = GameObject.Find("Spawnpoint");

            if (spawn != null)
            {
                transform.position = spawn.transform.position;

                Rigidbody2D rb = GetComponent<Rigidbody2D>();

                if (rb != null)
                {
                    rb.linearVelocity = Vector2.zero;
                }
            }
        }
    }
}