using UnityEngine;

public class AnimarBandeira : MonoBehaviour
{
    public Sprite[] frames;
    public float tempoTroca = 0.2f;

    private SpriteRenderer spriteRenderer;
    private int frameAtual;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        InvokeRepeating(nameof(TrocarFrame), tempoTroca, tempoTroca);
    }

    void TrocarFrame()
    {
        frameAtual++;

        if (frameAtual >= frames.Length)
        {
            frameAtual = 0;
        }

        spriteRenderer.sprite = frames[frameAtual];
    }
}