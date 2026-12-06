using UnityEngine;

/// <summary>
/// Director de la Zona 1 (poner UN objeto con este script en la escena):
///  - Zona segura inicial: el jugador empieza sin infectados cerca. Al salir de ella sube el peligro.
///  - Sala del jefe: al entrar, la puerta se sella y aparece SUJETO-00. No se sale hasta matarlo.
///  - Al morir el jefe: la puerta se abre, aparece un cofre de recompensa y se muestra "ZONA 1 COMPLETADA".
///  - Además (integración Zona 2): aparece el ascensor de servicio que lleva al Sector B.
/// </summary>
public class Zona1 : MonoBehaviour
{
    [Header("Zona segura")]
    [Tooltip("Cuando el jugador pasa de esta X sale de la zona segura.")]
    [SerializeField] private float xFinZonaSegura = 10f;

    [Header("Sala del jefe")]
    [Tooltip("Prefab Infectado (se usa para crear el jefe y sus esbirros).")]
    [SerializeField] private GameObject prefabInfectado;
    [Tooltip("Esquina inferior izquierda de la zona interior de la sala.")]
    [SerializeField] private Vector2 salaMin = new Vector2(70f, -22f);
    [Tooltip("Esquina superior derecha de la zona interior de la sala.")]
    [SerializeField] private Vector2 salaMax = new Vector2(86f, -8f);
    [Tooltip("Cuántas unidades dentro de la sala debe entrar el jugador para que se selle.")]
    [SerializeField] private float margenEntrada = 2.5f;
    [SerializeField] private Vector2 puertaPos = new Vector2(69.5f, -15f);
    [SerializeField] private Vector2 puertaTam = new Vector2(1f, 2f);
    [SerializeField] private Vector2 jefePos = new Vector2(79f, -15f);

    private Transform jugador;
    private bool salioDeZonaSegura;
    private bool jefeActivo;
    private bool completada;
    private GameObject puerta;
    private JefeInfectado jefe;
    private Salud saludJefe;
    private static Sprite spritePuerta;

    private void Start()
    {
        HUDJugador.Objetivo("ZONA SEGURA: prepárate. Abre el cofre y sal cuando estés listo");
    }

    private void Update()
    {
        if (jugador == null)
        {
            GameObject j = GameObject.FindGameObjectWithTag("Player");
            if (j == null) return;
            jugador = j.transform;
        }

        Vector2 p = jugador.position;

        if (!salioDeZonaSegura && p.x > xFinZonaSegura)
        {
            salioDeZonaSegura = true;
            HUDJugador.Banner("ZONA 1", "INFECTADOS DETECTADOS", EstiloUI.RojoAlerta, 3.5f);
            HUDJugador.Objetivo("Explora el complejo, consigue armas y llega a la cámara de contención");
        }

        if (!jefeActivo && !completada && DentroDeSala(p, margenEntrada)) ActivarJefe();
    }

    private bool DentroDeSala(Vector2 p, float margen)
    {
        return p.x >= salaMin.x + margen && p.x <= salaMax.x && p.y >= salaMin.y && p.y <= salaMax.y;
    }

    // ------------------------------------------------------------------ jefe

    private void ActivarJefe()
    {
        jefeActivo = true;
        CrearPuerta();
        AudioJuego.Reproducir(Sonido.Puerta);
        AudioJuego.Reproducir(Sonido.RugidoJefe);
        AudioJuego.Musica(Pista.Jefe);
        HUDJugador.Banner("CÁMARA DE CONTENCIÓN", "LA SALIDA HA SIDO SELLADA", EstiloUI.Naranja, 3.5f);
        HUDJugador.Objetivo("Elimina a SUJETO-00 para abrir la salida");

        if (prefabInfectado == null)
        {
            Debug.LogError("Zona1: falta asignar el prefab Infectado.");
            Completar();
            return;
        }

        GameObject go = Instantiate(prefabInfectado, jefePos, Quaternion.identity);
        go.name = "SUJETO-00 (Jefe)";
        go.transform.localScale = Vector3.one * 2.3f;

        Infectado inf = go.GetComponent<Infectado>();
        Salud salud = go.GetComponent<Salud>();
        inf.Configurar(2.3f, 25, 40f, 60f, 1.0f);
        inf.Alertar();
        salud.ConfigurarMaxima(900);
        Color color = new Color(0.78f, 0.35f, 0.45f);
        salud.FijarColorBase(color);

        jefe = go.AddComponent<JefeInfectado>();
        jefe.Iniciar(prefabInfectado, color);
        saludJefe = salud;
        salud.AlMorir.AddListener(AlMorirJefe);
        HUDJugador.MostrarJefe("SUJETO-00  //  PRIMER INFECTADO", salud);
    }

    private void AlMorirJefe()
    {
        Vector3 donde = jefe != null ? jefe.transform.position : (Vector3)jefePos;
        if (jefe != null) jefe.EliminarEsbirros();
        HUDJugador.OcultarJefe();

        // Recompensa: un cofre con arma aleatoria donde cayó el jefe
        GameObject cofre = new GameObject("Cofre (Recompensa)");
        cofre.transform.position = new Vector3(donde.x, donde.y, 0f);
        cofre.AddComponent<Cofre>().Configurar(TipoArma.Rifle, true);

        EstadoPartida.SumarPuntos(1000); // bonificación por el jefe
        AudioJuego.Reproducir(Sonido.RugidoJefe, 0.8f, 0.7f);
        Completar();
    }

    private void Completar()
    {
        completada = true;
        if (puerta != null) Destroy(puerta);
        AudioJuego.Musica(Pista.Exploracion);

        // Ascensor de servicio hacia la Zona 2, dentro de la cámara del jefe
        Vector2 posAscensor = new Vector2(salaMax.x - 2f, (salaMin.y + salaMax.y) * 0.5f);
        Ascensor.Crear(posAscensor, Ascensor.Modo.SiguienteNivel, true);

        HUDJugador.Banner("ZONA 1 COMPLETADA", "SUJETO-00 NEUTRALIZADO  //  ASCENSOR AL SECTOR B DESBLOQUEADO", EstiloUI.VerdeToxico, 6f);
        HUDJugador.Objetivo("Recoge la recompensa y toma el ascensor de servicio (al fondo de la cámara) con E");
    }

    // ------------------------------------------------------------------ puerta

    private void CrearPuerta()
    {
        puerta = new GameObject("PuertaSellada");
        puerta.transform.position = new Vector3(puertaPos.x, puertaPos.y, 0f);

        SpriteRenderer sr = puerta.AddComponent<SpriteRenderer>();
        sr.sprite = SpritePuerta();
        sr.sortingOrder = 6;
        puerta.transform.localScale = new Vector3(puertaTam.x, puertaTam.y, 1f);

        BoxCollider2D c = puerta.AddComponent<BoxCollider2D>();
        c.size = Vector2.one; // el tamaño real lo da la escala
    }

    /// <summary>Barrera de rayas rojas y negras (se crea por código, no necesita imagen).</summary>
    public static Sprite SpritePuerta()
    {
        if (spritePuerta != null) return spritePuerta;
        const int n = 16;
        Texture2D tex = new Texture2D(n, n, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;
        Color rojo = EstiloUI.RojoAlerta;
        Color negro = EstiloUI.Fondo;
        for (int x = 0; x < n; x++)
            for (int y = 0; y < n; y++)
            {
                bool borde = x == 0 || y == 0 || x == n - 1 || y == n - 1;
                bool raya = ((x + y) / 4) % 2 == 0;
                tex.SetPixel(x, y, borde ? negro : (raya ? rojo : negro));
            }
        tex.Apply();
        spritePuerta = Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), n);
        return spritePuerta;
    }
}
