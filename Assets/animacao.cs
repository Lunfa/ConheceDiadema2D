using UnityEngine;

public class AnimacaoCachorro : MonoBehaviour
{
    public Sprite[] frames;
    public float velocidade = 0.2f;

    private SpriteRenderer spriteRenderer;
    private int frameAtual;
    private float timer;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= velocidade)
        {
            timer = 0f;

            frameAtual++;

            if (frameAtual >= frames.Length)
                frameAtual = 0;

            spriteRenderer.sprite = frames[frameAtual];
        }
    }
}