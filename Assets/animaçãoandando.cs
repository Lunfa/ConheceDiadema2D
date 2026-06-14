using UnityEngine;

public class AnimacaoAndando : MonoBehaviour
{
    
    [Header("Andando")]
    public Sprite andando1;
    public Sprite andando2;

    public float tempoTroca = 0.2f;

    private SpriteRenderer sr;
    private float timer;
    private bool frame;
    public Animator anim;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        
    }

    void Update()
    {
        if (!GetComponent<Moviemntodojogador>().enabled)
        
{
    return;
}
        bool andando =
            Input.GetKey(KeyCode.W) ||
            Input.GetKey(KeyCode.A) ||
            Input.GetKey(KeyCode.S) ||
            Input.GetKey(KeyCode.D);

        timer += Time.deltaTime;

        if (timer >= tempoTroca)
        {
            timer = 0;
            frame = !frame;

            if (andando)
            {
                sr.sprite = frame ? andando1 : andando2;
            }
            
        }
    }
}
