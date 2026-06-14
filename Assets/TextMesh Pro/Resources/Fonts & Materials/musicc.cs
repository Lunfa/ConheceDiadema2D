using UnityEngine;

public class NotaMusical : MonoBehaviour
{
    public float velocidadeSubida = 1.5f;
    public float amplitude = 0.3f;
    public float frequencia = 2f;
    public float alturaMaxima = 3f;

    private Vector3 posicaoInicial;
    private SpriteRenderer sr;
    private float yInicial;

    void Start()
    {
        posicaoInicial = transform.position;
        yInicial = transform.position.y;
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        float novaY = transform.position.y + velocidadeSubida * Time.deltaTime;

        float deslocamentoX =
            Mathf.Sin(Time.time * frequencia) * amplitude;

        transform.position = new Vector3(
            posicaoInicial.x + deslocamentoX,
            novaY,
            transform.position.z
        );

        float progresso =
            (novaY - yInicial) / alturaMaxima;

        Color cor = sr.color;
        cor.a = Mathf.Lerp(1f, 0f, progresso);
        sr.color = cor;

        if (progresso >= 1f)
        {
            Destroy(gameObject);
        }
    }
}