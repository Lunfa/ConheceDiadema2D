using UnityEngine;
using UnityEngine.SceneManagement;

public class MovimentoBombeiro : MonoBehaviour
{
    public float velocidade = 5f;

    private Rigidbody2D rb;

    private float moveX;
    private float moveY;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (SceneManager.GetActiveScene().name == "Corpo de Bombeiross")
        {
            rb.gravityScale = 0;

            // Teclado
            float horizontal = Input.GetAxisRaw("Horizontal");
            float vertical = Input.GetAxisRaw("Vertical");

            // Soma teclado + mobile
            float direcaoX = horizontal + moveX;
            float direcaoY = vertical + moveY;

            // Virar personagem
            if (direcaoX > 0)
            {
                transform.localScale = new Vector3(1, 1, 1);
            }
            else if (direcaoX < 0)
            {
                transform.localScale = new Vector3(-1, 1, 1);
            }

            // Movimento
            Vector3 movimento = new Vector3(direcaoX, direcaoY, 0);

            transform.position += movimento.normalized * velocidade * Time.deltaTime;
        }
        else
        {
            rb.gravityScale = 1;
        }
    }

    // ===== BOTÕES MOBILE =====

    public void MoveUp(bool press)
    {
        moveY = press ? 1 : 0;
    }

    public void MoveDown(bool press)
    {
        moveY = press ? -1 : 0;
    }

    public void MoveLeft(bool press)
    {
        moveX = press ? -1 : 0;
    }

    public void MoveRight(bool press)
    {
        moveX = press ? 1 : 0;
    }
}