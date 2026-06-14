using UnityEngine;

public class Flutuar : MonoBehaviour
{
    public float velocidade = 2f;
    public float altura = 0.5f;

    private Vector3 posicaoInicial;

    void Start()
    {
        posicaoInicial = transform.position;
    }

    void Update()
    {
        float y = Mathf.Sin(Time.time * velocidade) * altura;
        transform.position = posicaoInicial + new Vector3(0, y, 0);
    }
}