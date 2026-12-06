using UnityEngine;

/// <summary>
/// Movimiento top-down de REQUIEM-01 "Specter" (WASD / flechas) y rotación hacia el ratón.
/// Requiere Rigidbody2D (Gravity Scale = 0) y un Collider2D.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class JugadorMovimiento : MonoBehaviour
{
    [Header("Movimiento")]
    [SerializeField] private float velocidad = 5f;

    [Header("Apuntado")]
    [Tooltip("Objeto hijo VACÍO que gira hacia el ratón y contiene el PuntoDisparo. El sprite del personaje NO va aquí (lo maneja AnimadorDireccional).")]
    [SerializeField] private Transform pivoteApuntado;

    private Rigidbody2D rb;
    private Camera camara;
    private Vector2 entrada;
    private Salud salud;

    public Vector2 DireccionApuntado { get; private set; } = Vector2.right;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        salud = GetComponent<Salud>();
        camara = Camera.main;
    }

    private void Update()
    {
        if (salud != null && salud.EstaMuerto) { entrada = Vector2.zero; return; }

        entrada = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")).normalized;

        if (camara != null)
        {
            Vector3 raton = camara.ScreenToWorldPoint(Input.mousePosition);
            Vector2 dir = (Vector2)(raton - transform.position);
            if (dir.sqrMagnitude > 0.001f) DireccionApuntado = dir.normalized;
        }

        if (pivoteApuntado != null)
        {
            float angulo = Mathf.Atan2(DireccionApuntado.y, DireccionApuntado.x) * Mathf.Rad2Deg;
            pivoteApuntado.rotation = Quaternion.Euler(0f, 0f, angulo);
        }
    }

    private void FixedUpdate()
    {
        rb.velocity = entrada * velocidad;
    }
}
