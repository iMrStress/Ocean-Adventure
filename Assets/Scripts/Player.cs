using UnityEngine;
using UnityEngine.SceneManagement;

public class MovimientoBuzo : MonoBehaviour
{
    public float velocidadHorizontal = 3f;
    public float fuerzaVertical = 10f;
    public float limiteSuperior = 3f;
    public float limiteInferior = -3f;
    public int vidas = 3;
    public GameObject pantallaGameOver;

    public GameObject vida1;
    public GameObject vida2;
    public GameObject vida3;
    private Rigidbody2D rb;
    private float movimientoVertical;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        movimientoVertical = Input.GetAxis("Vertical");
    }

    void FixedUpdate()
    {
        // Movimiento vertical con fuerza
        rb.AddForce(Vector2.up * movimientoVertical * fuerzaVertical);

        // Mantener en X sin moverse
        rb.linearVelocity = new Vector2(
            0,
            rb.linearVelocity.y
        );

        // Limitar altura
        float yClamped = Mathf.Clamp(transform.position.y, limiteInferior, limiteSuperior);
        transform.position = new Vector2(transform.position.x, yClamped);

        // Inclinación suave
        float inclinacion = rb.linearVelocity.y * -3f;
        transform.rotation = Quaternion.Euler(0, 0, inclinacion);

    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemigo"))
        {
            Debug.Log("Golpe detectado");
            vidas--;

            if (vidas == 2)
                vida3.SetActive(false);

            if (vidas == 1)
                vida2.SetActive(false);

            if (vidas <= 0)
            {
                vida1.SetActive(false);
                pantallaGameOver.SetActive(true);
                Time.timeScale = 0;
            }
        }
        if (collision.tag == "Siguiente")
        {
            SceneManager.LoadScene(1);
        }
        if (collision.tag == "Siguiente1")
        {
            SceneManager.LoadScene(2);
        }
    }
}
