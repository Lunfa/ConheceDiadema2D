using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerInsistente : MonoBehaviour
{
    private static PlayerInsistente instancia;

    void Awake()
    {
        if (instancia != null && instancia != this)
        {
            Destroy(gameObject);
            return;
        }

        instancia = this;
        DontDestroyOnLoad(gameObject);

        SceneManager.sceneLoaded += QuandoCarregarCena;
    }

    void QuandoCarregarCena(Scene cena, LoadSceneMode modo)
    {
        if (cena.name == "MenuInicial")
        {
            instancia = null;
            Destroy(gameObject);
        }
    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= QuandoCarregarCena;

        if (instancia == this)
            instancia = null;
    }
}