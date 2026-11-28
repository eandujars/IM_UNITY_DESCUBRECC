using UnityEngine;

public class MovimientoJugador : MonoBehaviour
{
    public float velocidad = 5f;
    private Rigidbody2D rb;
    private Animator anim;
    private Vector2 movimiento;
    private Vector2 ultimaDireccion = new Vector2(0, -1); // Empieza mirando de frente

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();

        if (rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0;
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        }
    }

    void Update()
    {
        float moverX = 0f;
        float moverY = 0f;

        if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D)) moverX = 1f;
        if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A)) moverX = -1f;
        if (Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.W)) moverY = 1f;
        if (Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.S)) moverY = -1f;

        movimiento = new Vector2(moverX, moverY).normalized;

        bool seMueve = movimiento.sqrMagnitude > 0.01f;

        if (seMueve)
        {
            ultimaDireccion = movimiento;
        }

        if (anim != null)
        {
            anim.SetBool("IsMoving", seMueve);
            anim.SetFloat("MoveX", ultimaDireccion.x);
            anim.SetFloat("MoveY", ultimaDireccion.y);
        }
    }

    void FixedUpdate()
    {
        rb.linearVelocity = movimiento * velocidad;
    }
}
