using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Disparo de REQUIEM-01: clic izquierdo dispara, R recarga.
/// Munición limitada (cargador + reserva), según la gestión de recursos del GDD.
/// </summary>
[RequireComponent(typeof(JugadorMovimiento))]
public class JugadorDisparo : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private Bala prefabBala;
    [Tooltip("Punto desde donde salen las balas (hijo del pivote de apuntado).")]
    [SerializeField] private Transform puntoDisparo;
    [SerializeField] private AudioClip sonidoDisparo;
    private AudioSource audioSource;

    [Header("Arma")]
    [SerializeField] private string nombreArma = "Pistola M9-R";
    [SerializeField] private int danio = 25;
    [SerializeField] private float cadencia = 0.25f;      // segundos entre disparos
    [SerializeField] private float velocidadBala = 14f;
    [SerializeField] private int tamanioCargador = 12;
    [SerializeField] private int municionReserva = 36;
    [SerializeField] private float tiempoRecarga = 1.2f;

    [Header("Eventos")]
    public UnityEvent<int, int> AlCambiarMunicion; // (cargador, reserva)

    public string NombreArma => nombreArma;
    public int MunicionCargador { get; private set; }
    public int MunicionReserva => municionReserva;

    private JugadorMovimiento movimiento;
    private Salud salud;
    private float siguienteDisparo;
    private bool recargando;

    private void Awake()
    {
        movimiento = GetComponent<JugadorMovimiento>();
        salud = GetComponent<Salud>();

        audioSource = GetComponent<AudioSource>();

        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        MunicionCargador = tamanioCargador;
    }

    private void Start() => NotificarMunicion();

    private void Update()
    {
        if (salud != null && salud.EstaMuerto) return;

        if (Input.GetKeyDown(KeyCode.R)) IntentarRecargar();

        if (Input.GetMouseButton(0) && Time.time >= siguienteDisparo && !recargando)
        {
            if (MunicionCargador > 0) Disparar();
            else IntentarRecargar();
        }
    }

    private void Disparar()
    {
        siguienteDisparo = Time.time + cadencia;
        MunicionCargador--;

        if (sonidoDisparo != null)
        {
            audioSource.PlayOneShot(sonidoDisparo);
        }


        Vector2 dir = movimiento.DireccionApuntado;
        Vector3 origen = puntoDisparo != null ? puntoDisparo.position : transform.position;
        Bala bala = Instantiate(prefabBala, origen, Quaternion.Euler(0, 0, Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg));
        bala.Inicializar(dir, velocidadBala, danio, gameObject);

        NotificarMunicion();
    }

    private void IntentarRecargar()
    {
        if (recargando || MunicionCargador == tamanioCargador || municionReserva <= 0) return;
        recargando = true;
        Invoke(nameof(TerminarRecarga), tiempoRecarga);
    }

    private void TerminarRecarga()
    {
        int necesaria = tamanioCargador - MunicionCargador;
        int cargada = Mathf.Min(necesaria, municionReserva);
        MunicionCargador += cargada;
        municionReserva -= cargada;
        recargando = false;
        NotificarMunicion();
    }

    public void AgregarMunicion(int cantidad)
    {
        municionReserva += cantidad;
        NotificarMunicion();
    }

    private void NotificarMunicion() => AlCambiarMunicion?.Invoke(MunicionCargador, municionReserva);
}
