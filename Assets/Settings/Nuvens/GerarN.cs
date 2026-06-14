using UnityEngine;

public class GeradorDeNuvens : MonoBehaviour
{
    public GameObject nuvemPrefab;

    public float tempoMin = 1f;
    public float tempoMax = 3f;

    public float alturaMin = 2f;
    public float alturaMax = 5f;

    void Start()
    {
        Invoke("SpawnarNuvem", 1f);
    }

    void SpawnarNuvem()
    {
        float altura = Random.Range(alturaMin, alturaMax);

        Vector3 posicao = new Vector3(10f, altura, 0f);

        Instantiate(nuvemPrefab, posicao, Quaternion.identity);

        float proximoTempo = Random.Range(tempoMin, tempoMax);
        Invoke("SpawnarNuvem", proximoTempo);
    }
}