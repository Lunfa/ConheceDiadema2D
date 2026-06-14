using UnityEngine;
using UnityEngine.SceneManagement;

public class spawwdobigode2 : MonoBehaviour
{
    void Awake()
    {
        DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded += QuandoCarregarCena;
    }

    void QuandoCarregarCena(Scene scene, LoadSceneMode mode)
    {
        GameObject spawn = GameObject.Find("SpawnPoint");

        if (spawn != null)
        {
            transform.position = spawn.transform.position;
        }

        transform.localScale = Vector3.one;
        transform.rotation = Quaternion.identity;
    }
}