using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(SpriteRenderer))]
public class PandillaPatrulla : MonoBehaviour
{
    [Header("Sprites Frontal (Abajo)")]
    public Sprite frontalIdle;
    public Sprite frontalCorrer;

    [Header("Sprites Espalda (Arriba)")]
    public Sprite espaldaIdle;
    public Sprite espaldaCorrer;

    [Header("Sprites Derecha")]
    public Sprite derechaIdle;
    public Sprite derechaCorrer;

    [Header("Sprites Izquierda")]
    public Sprite izquierdaIdle;
    public Sprite izquierdaCorrer;

    [Header("Recorrido y Velocidad")]
    public Transform[] puntosRuta;
    public float velocidad = 3f;
    public float tiempoParadaEnPunto = 0.6f;
    public float velocidadPasos = 8f; // Qué tan rápido alternan entre Idle y Correr

    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private int indicePunto = 0;
    private float temporizadorParada = 0f;
    private Vector2 ultimaDireccion = Vector2.down;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();

        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.freezeRotation = true;
    }

    private void FixedUpdate()
    {
        if (puntosRuta == null || puntosRuta.Length == 0) return;

        // Si están parados en un punto mirando hacia un lado (Idle)
        if (temporizadorParada > 0f)
        {
            temporizadorParada -= Time.fixedDeltaTime;
            ActualizarSprite(ultimaDireccion, false);
            return;
        }

        Transform objetivo = puntosRuta[indicePunto];
        Vector2 posicionActual = rb.position;
        Vector2 posicionObjetivo = objetivo.position;

        Vector2 direccion = (posicionObjetivo - posicionActual).normalized;
        if (direccion.sqrMagnitude > 0.001f)
        {
            ultimaDireccion = direccion;
        }

        // Alterna entre el sprite de Correr e Idle para simular los pasos
        bool pasoCorrer = Mathf.Sin(Time.time * velocidadPasos) > 0f;
        ActualizarSprite(ultimaDireccion, pasoCorrer);

        Vector2 nuevaPosicion = Vector2.MoveTowards(posicionActual, posicionObjetivo, velocidad * Time.fixedDeltaTime);
        rb.MovePosition(nuevaPosicion);

        if (Vector2.Distance(nuevaPosicion, posicionObjetivo) < 0.05f)
        {
            indicePunto = (indicePunto + 1) % puntosRuta.Length;
            temporizadorParada = tiempoParadaEnPunto;
        }
    }

    private void ActualizarSprite(Vector2 dir, bool corriendo)
    {
        if (Mathf.Abs(dir.x) > Mathf.Abs(dir.y))
        {
            if (dir.x > 0)
                sr.sprite = corriendo ? derechaCorrer : derechaIdle;
            else
                sr.sprite = corriendo ? izquierdaCorrer : izquierdaIdle;
        }
        else
        {
            if (dir.y > 0)
                sr.sprite = corriendo ? espaldaCorrer : espaldaIdle;
            else
                sr.sprite = corriendo ? frontalCorrer : frontalIdle;
        }
    }
}
