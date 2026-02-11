using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class PlayerController : MonoBehaviour
{
    public float jumpForce = 8f;
    private Rigidbody2D rb;
    private bool isGrounded;

    public GameObject winText; // Arrastra aquí el WinText del Canvas

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        Time.timeScale = 1f; // por si venías de una escena pausada
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
            return;
        }

        if (collision.gameObject.CompareTag("Obstacle"))
        {
            // Miramos desde qué lado chocamos
            foreach (ContactPoint2D contact in collision.contacts)
            {
                // Si caemos desde arriba, nos apoyamos
                if (contact.normal.y > 0.5f)
                {
                    isGrounded = true;
                    return;
                }
            }

            // Si no es desde arriba, morimos
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground") || collision.gameObject.CompareTag("Obstacle"))
        {
            isGrounded = false;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Goal"))
        {
            Debug.Log("¡Nivel completado! 🏆");

            if (winText != null)
            {
                winText.SetActive(true); // mostrar texto de victoria
            }

            Time.timeScale = 0f; // parar el juego al ganar
        }
    }
}
