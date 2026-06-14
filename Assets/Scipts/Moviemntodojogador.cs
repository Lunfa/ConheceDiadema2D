using UnityEngine;

public class Moviemntodojogador : MonoBehaviour

{public static bool podeMover = true;
    public float velocidade = 5f;
    public float forcaPulo = 7f;

    private Rigidbody2D rb;
    private bool estaNoChao;
    public float inputMobile = 0;
public bool puloMobile = false;


    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        podeMover = true;
    }

    void Update()
    {
        if (!podeMover)
{
    rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
    return;
}
        // ===== MOVIMENTO =====
        float input = inputMobile;

if(Input.GetKey(KeyCode.A))
{
    input=-1;
}
else if(Input.GetKey(KeyCode.D))
{
    input=1;
}
        rb.linearVelocity = new Vector2(input * velocidade, rb.linearVelocity.y);

        // ===== VIRAR PERSONAGEM =====
        if (input > 0)
        {
            transform.localScale = new Vector3(1, 1, 1);
        }
        else if (input < 0)
        {
            transform.localScale = new Vector3(-1, 1, 1);
        }

        // ===== PULO (W ou SPACE) =====
       if ((Input.GetKeyDown(KeyCode.W) ||
     Input.GetKeyDown(KeyCode.Space) ||
     puloMobile) && estaNoChao)
{
    rb.linearVelocity = new Vector2(rb.linearVelocity.x, forcaPulo);
    puloMobile = false;
}
    }

    // ===== DETECTAR CHÃO =====
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Chao"))
        {
            estaNoChao = true;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Chao"))
        {
            estaNoChao = false;
        }
    }
    public void AndarEsquerda()
{
    inputMobile = -1;
}

public void AndarDireita()
{
    inputMobile = 1;
}

public void PararAndar()
{
    inputMobile = 0;
}

public void Pular()
{
    puloMobile = true;
}
}