using UnityEngine;

/// <summary>
/// IA básica de los Infectados (GDD, sección III-C):
///  - Persecución: detectan al jugador en proximidad y lo persiguen.
///  - Ataque cuerpo a cuerpo: dañan al hacer contacto.
///  - Resistencia: aguantan varios disparos (componente Salud).
///  - Movimiento errático: deambulan con tambaleo cuando no ven al jugador.
/// Requiere Rigidbody2D (Gravity Scale = 0), Collider2D y Salud.
/// </summary>
[RequireComponent(typeof(Rigidbody2D), typeof(Salud))]
public class Infectado : MonoBehaviour
{
    [Header("Detección")]
    [SerializeField] private float radioDeteccion = 6f;
    [SerializeField] private float radioPerderObjetivo = 9f;

    [Header("Movimiento")]
    [SerializeField] private float velocidadPersecucion = 2.5f;
    [SerializeField] private float velocidadDeambular = 0.8f;
    [Tooltip("Cuánto se tambalea al caminar (movimiento errático).")]
    [SerializeField] private float tambaleo = 0.35f;

    [Header("Ataque")]
    [SerializeField] private int danioContacto = 10;
    [SerializeField] private float tiempoEntreAtaques = 0.8f;

    [Header("Botín al morir (opcional)")]
    [SerializeField] private GameObject[] posiblesDrops;
    [Range(0f, 1f)][SerializeField] private float probabilidadDrop = 0.3f;

    private Rigidbody2D rb;
    private Salud salud;
    private Transform jugador;
    private bool persiguiendo;
    private Vector2 dirDeambular;
    private float cambioDeambular;
    private float siguienteAtaque;
    private float semilla;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
        salud = GetComponent<Salud>();
        salud.AlMorir.AddListener(Morir);
        semilla = Random.value * 100f;
    }

    private void Start()
    {
        GameObject j = GameObject.FindGameObjectWithTag("Player");
        if (j != null) jugador = j.transform;
    }

    private void FixedUpdate()
    {
        if (salud.EstaMuerto) return;

        Vector2 direccion;
        float velocidad;

        if (jugador != null)
        {
            float dist = Vector2.Distance(transform.position, jugador.position);
            if (!persiguiendo && dist <= radioDeteccion) persiguiendo = true;
            else if (persiguiendo && dist > radioPerderObjetivo) persiguiendo = false;
        }

        if (persiguiendo && jugador != null)
        {
            direccion = ((Vector2)jugador.position - rb.position).normalized;
            velocidad = velocidadPersecucion;
        }
        else
        {
            if (Time.time >= cambioDeambular)
            {
                dirDeambular = Random.value < 0.3f ? Vector2.zero : Random.insideUnitCircle.normalized;
                cambioDeambular = Time.time + Random.Range(1f, 3f);
            }
            direccion = dirDeambular;
            velocidad = velocidadDeambular;
        }

        // Tambaleo: desvía la dirección de forma perpendicular con ruido
        if (direccion != Vector2.zero)
        {
            Vector2 perpendicular = new Vector2(-direccion.y, direccion.x);
            float ruido = (Mathf.PerlinNoise(semilla, Time.time * 2f) - 0.5f) * 2f;
            direccion = (direccion + perpendicular * ruido * tambaleo).normalized;
        }

        rb.velocity = direccion * velocidad;
        // La dirección del sprite (frente/espalda/lados) la maneja AnimadorDireccional.
    }

    private void OnCollisionStay2D(Collision2D col)
    {
        if (salud.EstaMuerto || !col.collider.CompareTag("Player") || Time.time < siguienteAtaque) return;

        Salud saludJugador = col.collider.GetComponentInParent<Salud>();
        if (saludJugador != null)
        {
            saludJugador.RecibirDanio(danioContacto);
            siguienteAtaque = Time.time + tiempoEntreAtaques;
        }
    }

    // Si lo disparan desde lejos, se activa y va por el jugador
    public void Alertar() => persiguiendo = true;

    private void Morir()
    {
        rb.velocity = Vector2.zero;
        foreach (Collider2D c in GetComponents<Collider2D>()) c.enabled = false;

        if (posiblesDrops != null && posiblesDrops.Length > 0 && Random.value <= probabilidadDrop)
            Instantiate(posiblesDrops[Random.Range(0, posiblesDrops.Length)], transform.position, Quaternion.identity);

        Destroy(gameObject, 0.15f);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(0.85f, 0.016f, 0.16f, 0.6f);
        Gizmos.DrawWireSphere(transform.position, radioDeteccion);
        Gizmos.color = new Color(0.97f, 0.5f, 0f, 0.4f);
        Gizmos.DrawWireSphere(transform.position, radioPerderObjetivo);
    }
}
