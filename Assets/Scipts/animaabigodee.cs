using UnityEngine;

public class IdleAnimation : MonoBehaviour
{
    public Sprite[] frames; // imagens da animação
    public float tempoTroca = 0.2f;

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

        if (timer >= tempoTroca)
        {
            timer = 0f;

            frameAtual++;

            if (frameAtual >= frames.Length)
            {
                frameAtual = 0;
            }

            spriteRenderer.sprite = frames[frameAtual];
        }
    }
}