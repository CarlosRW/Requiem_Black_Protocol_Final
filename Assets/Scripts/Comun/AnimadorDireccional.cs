using UnityEngine;

/// <summary>
/// Animación de 4 direcciones estilo Zelda top-down (frente, espalda, izquierda, derecha).
///
/// Usa una hoja de sprites de 3 columnas x 4 filas, cortada con el Sprite Editor (Grid 16x16).
/// Al cortarla, Unity nombra los sprites _0 ... _11 en este orden:
///   fila 0 (_0,_1,_2)   = ABAJO   / frente   (quieto, paso A, paso B)
///   fila 1 (_3,_4,_5)   = ARRIBA  / espalda
///   fila 2 (_6,_7,_8)   = IZQUIERDA
///   fila 3 (_9,_10,_11) = DERECHA
/// Arrastren los 12 sprites, en ese orden, al arreglo "Sprites" del Inspector.
///
/// - Jugador: mira hacia donde apunta el ratón (JugadorMovimiento.DireccionApuntado).
/// - Enemigos: miran hacia donde caminan (velocidad del Rigidbody2D).
/// </summary>
public class AnimadorDireccional : MonoBehaviour
{
    public enum Direccion { Abajo = 0, Arriba = 1, Izquierda = 2, Derecha = 3 }

    [SerializeField] private SpriteRenderer spriteRenderer;
    [Tooltip("12 sprites: _0 a _11 de la hoja cortada.")]
    [SerializeField] private Sprite[] sprites = new Sprite[12];
    [SerializeField] private float cuadrosPorSegundo = 8f;
    [Tooltip("Velocidad mínima para considerar que está caminando.")]
    [SerializeField] private float umbralMovimiento = 0.1f;

    public Direccion DireccionActual { get; private set; } = Direccion.Abajo;

    // Ciclo de caminar: paso A, quieto, paso B, quieto
    private static readonly int[] cicloCaminar = { 1, 0, 2, 0 };

    private Rigidbody2D rb;
    private JugadorMovimiento jugador;
    private Salud salud;
    private float temporizador;
    private int indiceCiclo;

    private void Awake()
    {
        if (spriteRenderer == null) spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        jugador = GetComponent<JugadorMovimiento>();
        salud = GetComponent<Salud>();
    }

    private void Update()
    {
        if (sprites == null || sprites.Length < 12 || spriteRenderer == null) return;

        Vector2 velocidad = rb != null ? rb.velocity : Vector2.zero;
        bool caminando = velocidad.magnitude > umbralMovimiento && (salud == null || !salud.EstaMuerto);

        // ¿Hacia dónde mira?
        Vector2 mirar = jugador != null ? jugador.DireccionApuntado : velocidad;
        if (mirar.sqrMagnitude > 0.0001f) DireccionActual = ADireccion(mirar);

        // Cuadro de animación
        int cuadro = 0;
        if (caminando)
        {
            temporizador += Time.deltaTime;
            if (temporizador >= 1f / cuadrosPorSegundo)
            {
                temporizador = 0f;
                indiceCiclo = (indiceCiclo + 1) % cicloCaminar.Length;
            }
            cuadro = cicloCaminar[indiceCiclo];
        }
        else
        {
            indiceCiclo = 0;
            temporizador = 0f;
        }

        Sprite s = sprites[(int)DireccionActual * 3 + cuadro];
        if (s != null) spriteRenderer.sprite = s;
    }

    public static Direccion ADireccion(Vector2 v)
    {
        if (Mathf.Abs(v.x) > Mathf.Abs(v.y))
            return v.x > 0 ? Direccion.Derecha : Direccion.Izquierda;
        return v.y > 0 ? Direccion.Arriba : Direccion.Abajo;
    }
}
