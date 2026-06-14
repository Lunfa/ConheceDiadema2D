using UnityEngine;

public class GatoAndando : MonoBehaviour
{
    public Sprite sprite1;
    public Sprite sprite2;

    public float velocidade = 2f;

    // velocidade da animação
    public float tempoTrocaFrame = 0.2f;

    public float limiteEsquerda = -7f;
    public float limiteDireita = 7f;

    private SpriteRenderer sr;
    private bool indoDireita = true;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();

        InvokeRepeating("TrocarSprite", 0f, tempoTrocaFrame);
    }

    void Update()
    {
        if (indoDireita)
        {
            transform.Translate(Vector2.right * velocidade * Time.deltaTime);

            // VIRADO PRA DIREITA
            transform.localScale = new Vector3(-1, 1, 1);

            if (transform.position.x >= limiteDireita)
            {
                indoDireita = false;
            }
        }
        else
        {
            transform.Translate(Vector2.left * velocidade * Time.deltaTime);

            // VIRADO PRA ESQUERDA
            transform.localScale = new Vector3(1, 1, 1);

            if (transform.position.x <= limiteEsquerda)
            {
                indoDireita = true;
            }
        }
    }

    void TrocarSprite()
    {
        if (sr.sprite == sprite1)
            sr.sprite = sprite2;
        else
            sr.sprite = sprite1;
    }
}