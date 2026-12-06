using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Disparo de REQUIEM-01. Clic izquierdo dispara, R recarga.
/// El jugador lleva como máximo 2 armas (ranuras 1 y 2):
///   Q / rueda del ratón / Tab / 1 y 2  -> cambiar de arma
///   E                                   -> recoger arma del suelo (con 2 armas, cambia la actual)
///   G                                   -> tirar el arma actual
/// La pistola usa los valores de abajo (los del prefab); las demás armas salen de CatalogoArmas.
/// </summary>
[RequireComponent(typeof(JugadorMovimiento))]
public class JugadorDisparo : MonoBehaviour
{
    public const int MaxArmas = 2;

    [Header("Referencias")]
    [SerializeField] private Bala prefabBala;
    [Tooltip("Punto desde donde salen las balas (hijo del pivote de apuntado).")]
    [SerializeField] private Transform puntoDisparo;

    [Header("Pistola inicial")]
    [SerializeField] private string nombreArma = "Pistola M9-R";
    [SerializeField] private int danio = 25;
    [SerializeField] private float cadencia = 0.25f;      // segundos entre disparos
    [SerializeField] private float velocidadBala = 14f;
    [SerializeField] private int tamanioCargador = 12;
    [SerializeField] private int municionReserva = 36;
    [SerializeField] private float tiempoRecarga = 1.2f;

    [Header("Eventos")]
    public UnityEvent<int, int> AlCambiarMunicion; // (cargador, reserva) del arma activa

    /// <summary>Se dispara al recoger, tirar o cambiar de arma (el HUD se actualiza con esto).</summary>
    public event System.Action AlCambiarArmas;

    // --- Estado del arma activa (mismos nombres que antes, por compatibilidad) ---
    public string NombreArma => Activa != null ? Activa.datos.nombre : "-";
    public int MunicionCargador => Activa != null ? Activa.cargador : 0;
    public int MunicionReserva => Activa != null ? Activa.reserva : 0;

    public EstadoArma Activa => ranuras[activa];
    public EstadoArma Ranura(int i) => ranuras[i];
    public int IndiceActivo => activa;
    public bool Recargando => recargando;
    public float ProgresoRecarga => recargando ? 1f - Mathf.Clamp01((finRecarga - Time.time) / Mathf.Max(0.01f, Activa.datos.tiempoRecarga)) : 1f;

    private readonly EstadoArma[] ranuras = new EstadoArma[MaxArmas];
    private int activa;

    private JugadorMovimiento movimiento;
    private Salud salud;
    private float siguienteDisparo;
    private bool recargando;
    private float finRecarga;

    private void Awake()
    {
        movimiento = GetComponent<JugadorMovimiento>();
        salud = GetComponent<Salud>();

        DatosArma pistola = CatalogoArmas.PistolaInicial(nombreArma, danio, cadencia, velocidadBala,
                                                         tamanioCargador, tiempoRecarga);
        ranuras[0] = new EstadoArma(pistola, tamanioCargador, municionReserva);

        // Partida: registra el inicio del nivel y recupera las armas que traía del nivel anterior
        EstadoPartida.AlIniciarNivel();
        RestaurarArmasGuardadas(pistola);

        if (GetComponent<JugadorInteraccion>() == null) gameObject.AddComponent<JugadorInteraccion>();
        HUDJugador.Asegurar();
    }

    private void Start() => Notificar();

    private void Update()
    {
        if (salud != null && salud.EstaMuerto) return;
        if (MenuPausa.EnPausa || GameOverUI.Activo || VictoriaUI.Activo) return; // no disparar mientras hay un menú abierto

        // Fin de recarga
        if (recargando && Time.time >= finRecarga) TerminarRecarga();

        // Cambiar / tirar arma
        if (Input.GetKeyDown(KeyCode.Q) || Input.GetKeyDown(KeyCode.Tab) || Input.GetAxisRaw("Mouse ScrollWheel") != 0f)
            RotarArma();
        if (Input.GetKeyDown(KeyCode.Alpha1)) SeleccionarRanura(0);
        if (Input.GetKeyDown(KeyCode.Alpha2)) SeleccionarRanura(1);
        if (Input.GetKeyDown(KeyCode.G)) TirarArmaActiva();

        if (Input.GetKeyDown(KeyCode.R)) IntentarRecargar();

        EstadoArma arma = Activa;
        if (arma == null || recargando || Time.time < siguienteDisparo) return;

        bool pulsado = arma.datos.automatica ? Input.GetMouseButton(0) : Input.GetMouseButtonDown(0);
        if (!pulsado) return;

        if (arma.cargador > 0) Disparar();
        else
        {
            if (arma.reserva <= 0)
            {
                AudioJuego.Reproducir(Sonido.SinMunicion);
                HUDJugador.Mensaje("Sin munición: busca cajas o cambia de arma");
                siguienteDisparo = Time.time + 0.35f;
            }
            IntentarRecargar();
        }
    }

    // ------------------------------------------------------------------ disparo

    private void Disparar()
    {
        EstadoArma arma = Activa;
        DatosArma d = arma.datos;
        siguienteDisparo = Time.time + d.cadencia;
        arma.cargador--;

        Vector2 dirBase = movimiento.DireccionApuntado;
        Vector3 origen = puntoDisparo != null ? puntoDisparo.position : transform.position;

        for (int i = 0; i < Mathf.Max(1, d.perdigones); i++)
        {
            float desvio = d.dispersion > 0f ? Random.Range(-d.dispersion, d.dispersion) : 0f;
            Vector2 dir = (Quaternion.Euler(0f, 0f, desvio) * dirBase).normalized;
            Bala bala = Instantiate(prefabBala, origen, Quaternion.Euler(0, 0, Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg));
            bala.Inicializar(dir, d.velocidadBala, d.danio, gameObject, d.vidaBala);
        }

        // Sonido según el arma (pesado para escopeta y francotirador)
        if (d.tipo == TipoArma.Escopeta || d.tipo == TipoArma.Francotirador)
            AudioJuego.Reproducir(Sonido.DisparoPesado, 0.9f, d.tipo == TipoArma.Francotirador ? 0.85f : 1f);
        else
            AudioJuego.Reproducir(Sonido.Disparo, 0.7f, d.tipo == TipoArma.Subfusil ? 1.25f : (d.tipo == TipoArma.Rifle ? 0.9f : 1f));

        Notificar();
    }

    private void IntentarRecargar()
    {
        EstadoArma arma = Activa;
        if (arma == null || recargando || arma.cargador == arma.datos.tamanioCargador || arma.reserva <= 0) return;
        recargando = true;
        finRecarga = Time.time + arma.datos.tiempoRecarga;
        AudioJuego.Reproducir(Sonido.Recarga, 0.8f);
        Notificar();
    }

    /// <summary>Si el jugador viene de otro nivel, recupera las armas y munición que llevaba.</summary>
    private void RestaurarArmasGuardadas(DatosArma pistola)
    {
        var guardadas = EstadoPartida.ArmasAlEntrar;
        if (guardadas == null || guardadas.Count == 0) return;

        for (int i = 0; i < MaxArmas; i++)
        {
            ranuras[i] = null;
            if (i >= guardadas.Count || guardadas[i] == null) continue;
            EstadoPartida.ArmaGuardada g = guardadas[i];
            DatosArma datos = g.tipo == TipoArma.Pistola ? pistola : CatalogoArmas.Obtener(g.tipo);
            ranuras[i] = new EstadoArma(datos, g.cargador, g.reserva);
        }
        if (ranuras[0] == null && ranuras[1] == null) ranuras[0] = new EstadoArma(pistola, tamanioCargador, municionReserva);
        activa = Mathf.Clamp(EstadoPartida.ArmaActivaAlEntrar, 0, MaxArmas - 1);
        if (ranuras[activa] == null) activa = ranuras[0] != null ? 0 : 1;
    }

    private void TerminarRecarga()
    {
        EstadoArma arma = Activa;
        recargando = false;
        if (arma == null) return;
        int necesaria = arma.datos.tamanioCargador - arma.cargador;
        int cargada = Mathf.Min(necesaria, arma.reserva);
        arma.cargador += cargada;
        arma.reserva -= cargada;
        Notificar();
    }

    private void CancelarRecarga() => recargando = false;

    // ------------------------------------------------------------------ gestión de armas

    public bool TieneArma(TipoArma tipo)
    {
        for (int i = 0; i < MaxArmas; i++)
            if (ranuras[i] != null && ranuras[i].datos.tipo == tipo) return true;
        return false;
    }

    private int ArmasLlevadas()
    {
        int n = 0;
        for (int i = 0; i < MaxArmas; i++) if (ranuras[i] != null) n++;
        return n;
    }

    /// <summary>Cambia a la otra arma (si lleva dos).</summary>
    public void RotarArma()
    {
        if (ArmasLlevadas() < 2) return;
        SeleccionarRanura(1 - activa);
    }

    public void SeleccionarRanura(int i)
    {
        if (i < 0 || i >= MaxArmas || ranuras[i] == null || i == activa) return;
        activa = i;
        CancelarRecarga();
        siguienteDisparo = Time.time + 0.15f; // pequeña espera al sacar el arma
        Notificar();
    }

    /// <summary>
    /// Equipa un arma. Si hay una ranura libre la usa; si no, reemplaza la actual y la devuelve
    /// (quien llama la deja caer al suelo). Devuelve null si no hubo que soltar nada.
    /// </summary>
    public EstadoArma RecogerArma(EstadoArma nueva)
    {
        EstadoArma soltada = null;
        int libre = ranuras[0] == null ? 0 : (ranuras[1] == null ? 1 : -1);
        if (libre >= 0) activa = libre;
        else soltada = ranuras[activa];

        ranuras[activa] = nueva;
        CancelarRecarga();
        siguienteDisparo = Time.time + 0.15f;
        Notificar();
        return soltada;
    }

    /// <summary>Si ya lleva esa arma, suma al arma que lleva la munición del arma del suelo.</summary>
    public void AbsorberMunicion(EstadoArma delSuelo)
    {
        for (int i = 0; i < MaxArmas; i++)
        {
            EstadoArma e = ranuras[i];
            if (e != null && e.datos.tipo == delSuelo.datos.tipo)
            {
                e.reserva = Mathf.Min(e.datos.reservaMaxima, e.reserva + delSuelo.cargador + delSuelo.reserva);
                break;
            }
        }
        Notificar();
    }

    public void TirarArmaActiva()
    {
        if (ArmasLlevadas() < 2)
        {
            HUDJugador.Mensaje("No puedes tirar tu única arma");
            return;
        }

        EstadoArma tirada = ranuras[activa];
        ranuras[activa] = null;
        activa = 1 - activa;
        CancelarRecarga();

        Vector2 dir = movimiento.DireccionApuntado;
        ArmaSuelo.Crear(tirada, transform.position + (Vector3)(dir * 0.8f));
        HUDJugador.Mensaje("Soltaste: " + tirada.datos.nombre);
        Notificar();
    }

    /// <summary>Las cajas de munición rellenan el arma en la mano (o la otra si esa ya está llena).</summary>
    public void AgregarMunicion(int cantidad)
    {
        for (int pasada = 0; pasada < 2; pasada++)
        {
            EstadoArma e = ranuras[pasada == 0 ? activa : 1 - activa];
            if (e == null || e.reserva >= e.datos.reservaMaxima) continue;
            int extra = Mathf.Max(1, Mathf.RoundToInt(cantidad * e.datos.factorMunicion));
            e.reserva = Mathf.Min(e.datos.reservaMaxima, e.reserva + extra);
            break;
        }
        Notificar();
    }

    private void Notificar()
    {
        AlCambiarMunicion?.Invoke(MunicionCargador, MunicionReserva);
        AlCambiarArmas?.Invoke();
    }
}
