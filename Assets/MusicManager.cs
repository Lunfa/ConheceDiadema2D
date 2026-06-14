using UnityEngine;
using UnityEngine.SceneManagement;

public class MusicManager : MonoBehaviour
{
    public static MusicManager instance;

    [Header("Musicas")]
    public AudioClip menuMusic;
    public AudioClip tutorialMusic;
    public AudioClip gameMusic;
    public AudioClip creditsMusic;

    private AudioSource audioSource;

    void Awake()
    {
        // Singleton
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        audioSource = GetComponent<AudioSource>();
    }

    void Start()
    {
        TrocarMusica(SceneManager.GetActiveScene().name);
    }

    void OnEnable()
    {
        SceneManager.sceneLoaded += QuandoCenaCarregar;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= QuandoCenaCarregar;
    }

    void QuandoCenaCarregar(Scene scene, LoadSceneMode mode)
    {
        TrocarMusica(scene.name);
    }

    void TrocarMusica(string nomeCena)
    {
        AudioClip novaMusica = null;

        switch (nomeCena)
        {
            case "MenuInicial":
                novaMusica = menuMusic;
                break;

            case "Tutorial":
                novaMusica = tutorialMusic;
                break;

            case "Cena1 Diadema":
            case "Bandeira diadema":
            case "Fase22":
            case "Corpo de Bombeiross":
            case "CasadoHiphop":
                novaMusica = gameMusic;
                break;

            case "Créditos":
                novaMusica = creditsMusic;
                break;
        }

        if (novaMusica != null && audioSource.clip != novaMusica)
        {
            audioSource.clip = novaMusica;
            audioSource.Play();
        }
    }
}