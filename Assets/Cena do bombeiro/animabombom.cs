using UnityEngine;

public class AnimacaoCarro : MonoBehaviour
{
    public SpriteRenderer spriteRenderer;

    public Sprite imagem1;
    public Sprite imagem2;

    public float tempoTroca = 0.5f;

    private float timer;
    private bool trocou;

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= tempoTroca)
        {
            timer = 0f;

            trocou = !trocou;

            if (trocou)
                spriteRenderer.sprite = imagem1;
            else
                spriteRenderer.sprite = imagem2;
        }
    }
}