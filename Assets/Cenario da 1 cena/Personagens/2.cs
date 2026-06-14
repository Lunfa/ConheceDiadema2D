using UnityEngine;

public class IdleSimples : MonoBehaviour
{
    public Sprite sprite1;
    public Sprite sprite2;

    public float tempoTroca = 0.5f;

    private SpriteRenderer sr;
    private float timer;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
    float input = Input.GetAxisRaw("Horizontal");

    if (input == 0) // parado
     {
        timer += Time.deltaTime;

        if (timer >= tempoTroca)
        {
            sr.sprite = (sr.sprite == sprite1) ? sprite2 : sprite1;
            timer = 0f;
        }
    }
    
    }
}