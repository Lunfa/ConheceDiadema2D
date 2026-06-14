using UnityEngine;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{void Start()
{
    Debug.Log("PLAYER COMEÇOU");
}void OnDestroy()
{
    Debug.Log("PLAYER REALMENTE DESTRUIDO");
}
    void Awake()
    {
        Debug.Log("PLAYER ACORDOU");
        DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded += QuandoCarregarCena;
    }

    void QuandoCarregarCena(Scene scene, LoadSceneMode mode)
    {Debug.Log("PLAYER FOI DESTRUIDO");
        GameObject spawn = GameObject.Find("SpawnPoint");

        if (spawn != null)
        {
            transform.position = spawn.transform.position;
        }
    }
}