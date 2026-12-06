using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// HUD de REQUIEM-01 (GDD, sección VII-A), construido por código con el estilo del juego:
///  - abajo a la izquierda: barra de vida
///  - abajo a la derecha: las 2 ranuras de arma (icono, nombre, munición) y recordatorio de teclas
///  - abajo al centro: aviso de interacción "[E] ..." y mensajes cortos
/// Lo crea solo JugadorDisparo (HUDJugador.Asegurar). No hace falta ponerlo en la escena.
/// </summary>
public class HUDJugador : MonoBehaviour
{
    private static HUDJugador instancia;

    private Salud salud;
    private JugadorDisparo armas;

    // Vida
    private RectTransform rellenoVida;
    private Image imagenVida;
    private Text textoVida;

    // Ranuras
    private class VistaRanura
    {
        public Image marco, icono;
        public Text nombre, municion, tecla;
    }
    private readonly VistaRanura[] ranuras = new VistaRanura[JugadorDisparo.MaxArmas];
    private Text textoRecarga;

    // Centro
    private Text textoInteraccion;
    private Image fondoInteraccion;
    private Text textoMensaje;
    private float finMensaje;
    private string interaccionPendiente;

    // Objetivo, banner y barra del jefe
    private Text textoObjetivo;
    private CanvasGroup grupoBanner;
    private Text bannerTitulo, bannerSub;
    private float bannerInicio, bannerFin;
    private GameObject panelJefe;
    private Text jefeNombre;
    private RectTransform jefeRelleno;
    private Salud jefeSalud;

    // Puntuación, vidas y destello de daño (sistema de puntuación y vidas)
    private Text textoPuntos;
    private readonly Image[] iconosVida = new Image[EstadoPartida.VidasIniciales];
    private Image destelloDanio;
    private float alfaDestello;
    private int saludAnterior = -1;

    public static void Asegurar()
    {
        if (instancia != null) return;
        new GameObject("HUDJugador").AddComponent<HUDJugador>();
    }

    /// <summary>Texto de interacción (null para ocultar).</summary>
    public static void MostrarInteraccion(string texto)
    {
        if (instancia != null) instancia.interaccionPendiente = texto;
    }

    /// <summary>Mensaje corto en pantalla (2.5 s).</summary>
    public static void Mensaje(string texto)
    {
        if (instancia == null || instancia.textoMensaje == null) return;
        instancia.textoMensaje.text = texto.ToUpper();
        instancia.finMensaje = Time.unscaledTime + 2.5f;
    }

    /// <summary>Texto fijo de objetivo, arriba al centro.</summary>
    public static void Objetivo(string texto)
    {
        if (instancia != null && instancia.textoObjetivo != null) instancia.textoObjetivo.text = "OBJETIVO:  " + texto.ToUpper();
    }

    /// <summary>Cartel grande en pantalla que se desvanece solo.</summary>
    public static void Banner(string titulo, string subtitulo, Color color, float segundos)
    {
        if (instancia == null || instancia.grupoBanner == null) return;
        instancia.bannerTitulo.text = titulo;
        instancia.bannerTitulo.color = color;
        instancia.bannerSub.text = subtitulo;
        instancia.bannerInicio = Time.unscaledTime;
        instancia.bannerFin = Time.unscaledTime + segundos;
    }

    /// <summary>Barra de vida grande del jefe, arriba.</summary>
    public static void MostrarJefe(string nombre, Salud salud)
    {
        if (instancia == null || instancia.panelJefe == null) return;
        instancia.OcultarJefeInterno();
        instancia.jefeSalud = salud;
        instancia.jefeNombre.text = nombre;
        salud.AlCambiarSalud.AddListener(instancia.ActualizarJefe);
        instancia.ActualizarJefe(salud.SaludActual, salud.SaludMaxima);
        instancia.panelJefe.SetActive(true);
    }

    public static void OcultarJefe()
    {
        if (instancia != null) instancia.OcultarJefeInterno();
    }

    private void OcultarJefeInterno()
    {
        if (jefeSalud != null) jefeSalud.AlCambiarSalud.RemoveListener(ActualizarJefe);
        jefeSalud = null;
        if (panelJefe != null) panelJefe.SetActive(false);
    }

    private void ActualizarJefe(int actual, int maxima)
    {
        float t = maxima > 0 ? Mathf.Clamp01(actual / (float)maxima) : 0f;
        jefeRelleno.anchorMax = new Vector2(t, 1f);
    }

    private void Awake()
    {
        instancia = this;
        Construir();
    }

    private void OnDestroy()
    {
        if (instancia == this) instancia = null;
        EstadoPartida.AlCambiar -= ActualizarMarcador;
        if (salud != null) salud.AlCambiarSalud.RemoveListener(ActualizarVida);
        if (armas != null) armas.AlCambiarArmas -= ActualizarArmas;
    }

    private void Start()
    {
        EstadoPartida.AlCambiar += ActualizarMarcador;
        ActualizarMarcador();

        GameObject jugador = GameObject.FindGameObjectWithTag("Player");
        if (jugador == null) return;
        salud = jugador.GetComponent<Salud>();
        armas = jugador.GetComponent<JugadorDisparo>();

        if (salud != null)
        {
            salud.AlCambiarSalud.AddListener(ActualizarVida);
            ActualizarVida(salud.SaludActual, salud.SaludMaxima);
        }
        if (armas != null)
        {
            armas.AlCambiarArmas += ActualizarArmas;
            ActualizarArmas();
        }
    }

    private void Update()
    {
        // Destello rojo al recibir daño (se apaga solo)
        if (destelloDanio != null)
        {
            alfaDestello = Mathf.MoveTowards(alfaDestello, 0f, Time.unscaledDeltaTime * 1.6f);
            Color cd = destelloDanio.color;
            cd.a = alfaDestello;
            destelloDanio.color = cd;
        }

        // Banner con aparición y desvanecido
        if (grupoBanner != null)
        {
            float a = 0f;
            if (Time.unscaledTime < bannerFin)
            {
                float entrada = Mathf.Clamp01((Time.unscaledTime - bannerInicio) / 0.4f);
                float salida = Mathf.Clamp01((bannerFin - Time.unscaledTime) / 0.8f);
                a = Mathf.Min(entrada, salida);
            }
            grupoBanner.alpha = a;
        }

        // Mensaje temporal
        if (textoMensaje != null)
            textoMensaje.gameObject.SetActive(Time.unscaledTime < finMensaje);

        // Aviso de interacción
        bool hay = !string.IsNullOrEmpty(interaccionPendiente);
        if (textoInteraccion != null)
        {
            textoInteraccion.gameObject.SetActive(hay);
            fondoInteraccion.gameObject.SetActive(hay);
            if (hay) textoInteraccion.text = "[E]  " + interaccionPendiente.ToUpper();
        }

        // Recarga: texto con porcentaje
        if (armas != null && textoRecarga != null)
        {
            bool rec = armas.Recargando;
            textoRecarga.gameObject.SetActive(rec);
            if (rec) textoRecarga.text = "RECARGANDO " + Mathf.RoundToInt(armas.ProgresoRecarga * 100f) + "%";
        }
    }

    // ------------------------------------------------------------------ actualización

    private void ActualizarVida(int actual, int maxima)
    {
        if (rellenoVida == null) return;
        if (saludAnterior >= 0 && actual < saludAnterior) alfaDestello = 0.35f; // respuesta visual al daño
        saludAnterior = actual;
        float t = maxima > 0 ? Mathf.Clamp01(actual / (float)maxima) : 0f;
        rellenoVida.anchorMax = new Vector2(t, 1f);
        imagenVida.color = t > 0.6f ? EstiloUI.VerdeToxico : (t > 0.3f ? EstiloUI.Naranja : EstiloUI.RojoAlerta);
        textoVida.text = actual + " / " + maxima;
    }

    private void ActualizarArmas()
    {
        if (armas == null) return;
        for (int i = 0; i < ranuras.Length; i++)
        {
            VistaRanura v = ranuras[i];
            EstadoArma e = armas.Ranura(i);
            bool activa = armas.IndiceActivo == i;

            v.marco.color = activa ? EstiloUI.Hex("39FF14", 0.9f) : EstiloUI.Hex("2B3A2D", 0.9f);
            v.tecla.color = activa ? EstiloUI.VerdeToxico : EstiloUI.TextoApagado;

            if (e == null)
            {
                v.icono.enabled = false;
                v.nombre.text = "VACÍO";
                v.nombre.color = EstiloUI.TextoApagado;
                v.municion.text = "";
                continue;
            }

            Sprite s = CatalogoArmas.Icono(e.datos);
            v.icono.enabled = s != null;
            v.icono.sprite = s;
            v.icono.preserveAspect = true;
            v.nombre.text = e.datos.nombre.ToUpper();
            v.nombre.color = activa ? Color.white : EstiloUI.TextoApagado;
            v.municion.text = e.cargador + " / " + e.reserva;
            v.municion.color = e.cargador == 0 ? EstiloUI.RojoAlerta : (activa ? EstiloUI.Amarillo : EstiloUI.TextoApagado);
        }
    }

    // ------------------------------------------------------------------ construcción

    private void Construir()
    {
        Canvas canvas = EstiloUI.CrearCanvas("UI_HUD", 50);
        canvas.transform.SetParent(transform, false);
        Transform raiz = canvas.transform;

        // Destello de daño: primero, para que quede detrás del resto del HUD
        destelloDanio = EstiloUI.CrearImagen("DestelloDanio", raiz, new Color(0.85f, 0.02f, 0.16f, 0f));
        EstiloUI.Estirar(destelloDanio.rectTransform);
        destelloDanio.raycastTarget = false;

        ConstruirMarcador(raiz);
        ConstruirVida(raiz);
        ConstruirArmas(raiz);
        ConstruirCentro(raiz);
        ConstruirSuperior(raiz);
    }

    /// <summary>Panel superior izquierdo: puntuación y vidas restantes.</summary>
    private void ConstruirMarcador(Transform raiz)
    {
        Vector2 ancla = new Vector2(0f, 1f);
        Image panel = EstiloUI.CrearImagen("PanelMarcador", raiz, EstiloUI.Hex("0A0F14", 0.78f));
        EstiloUI.Colocar(panel.rectTransform, ancla, new Vector2(30f, -24f), new Vector2(360f, 92f));
        panel.raycastTarget = false;
        Transform t = panel.transform;

        Image franja = EstiloUI.CrearImagen("Franja", t, EstiloUI.VerdeToxico);
        EstiloUI.Colocar(franja.rectTransform, new Vector2(0f, 1f), Vector2.zero, new Vector2(6f, 92f));
        franja.raycastTarget = false;

        Text etiqueta = EstiloUI.CrearTexto("Etiqueta", t, "PUNTUACIÓN", 18, EstiloUI.TextoApagado,
                                            FontStyle.Bold, TextAnchor.MiddleLeft);
        EstiloUI.Colocar(etiqueta.rectTransform, new Vector2(0f, 1f), new Vector2(22f, -8f), new Vector2(180f, 24f));

        textoPuntos = EstiloUI.CrearTexto("Puntos", t, "000000", 36, EstiloUI.Amarillo, FontStyle.Bold, TextAnchor.MiddleLeft);
        EstiloUI.Colocar(textoPuntos.rectTransform, new Vector2(0f, 0f), new Vector2(22f, 8f), new Vector2(200f, 50f));

        Text etiquetaVidas = EstiloUI.CrearTexto("EtiquetaVidas", t, "VIDAS", 18, EstiloUI.TextoApagado,
                                                 FontStyle.Bold, TextAnchor.MiddleLeft);
        EstiloUI.Colocar(etiquetaVidas.rectTransform, new Vector2(0f, 1f), new Vector2(232f, -8f), new Vector2(110f, 24f));

        for (int i = 0; i < iconosVida.Length; i++)
        {
            Image icono = EstiloUI.CrearImagen("Vida" + (i + 1), t, EstiloUI.VerdeToxico);
            EstiloUI.Colocar(icono.rectTransform, new Vector2(0f, 0f), new Vector2(232f + i * 38f, 18f), new Vector2(28f, 28f));
            icono.raycastTarget = false;
            iconosVida[i] = icono;
        }
    }

    private void ActualizarMarcador()
    {
        if (textoPuntos == null) return;
        textoPuntos.text = EstadoPartida.Puntuacion.ToString("000000");
        for (int i = 0; i < iconosVida.Length; i++)
            iconosVida[i].color = i < EstadoPartida.Vidas ? EstiloUI.VerdeToxico : EstiloUI.Hex("2B3A2D", 0.9f);
    }

    private void ConstruirSuperior(Transform raiz)
    {
        // Objetivo (arriba al centro)
        textoObjetivo = EstiloUI.CrearTexto("Objetivo", raiz, "", 22, EstiloUI.Amarillo, FontStyle.Bold, TextAnchor.MiddleCenter);
        EstiloUI.Colocar(textoObjetivo.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -18f), new Vector2(1500f, 34f));
        textoObjetivo.rectTransform.pivot = new Vector2(0.5f, 1f);
        Shadow so = textoObjetivo.gameObject.AddComponent<Shadow>();
        so.effectColor = new Color(0f, 0f, 0f, 0.9f);
        so.effectDistance = new Vector2(1.5f, -1.5f);

        // Banner grande
        GameObject b = new GameObject("Banner", typeof(RectTransform), typeof(CanvasGroup));
        b.transform.SetParent(raiz, false);
        grupoBanner = b.GetComponent<CanvasGroup>();
        grupoBanner.alpha = 0f;
        grupoBanner.blocksRaycasts = false;
        RectTransform rb = (RectTransform)b.transform;
        EstiloUI.Colocar(rb, new Vector2(0.5f, 0.5f), new Vector2(0f, 180f), new Vector2(1700f, 220f));
        Image fondo = EstiloUI.CrearImagen("Fondo", b.transform, EstiloUI.Hex("0A0F14", 0.72f));
        EstiloUI.Estirar(fondo.rectTransform);
        fondo.raycastTarget = false;
        bannerTitulo = EstiloUI.CrearTexto("Titulo", b.transform, "", 92, Color.white, FontStyle.Bold);
        EstiloUI.Colocar(bannerTitulo.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -20f), new Vector2(1650f, 110f));
        bannerTitulo.rectTransform.pivot = new Vector2(0.5f, 1f);
        bannerSub = EstiloUI.CrearTexto("Sub", b.transform, "", 30, EstiloUI.TextoClaro, FontStyle.Bold);
        EstiloUI.Colocar(bannerSub.rectTransform, new Vector2(0.5f, 0f), new Vector2(0f, 28f), new Vector2(1650f, 44f));
        bannerSub.rectTransform.pivot = new Vector2(0.5f, 0f);

        // Barra del jefe
        Image panel = EstiloUI.CrearImagen("PanelJefe", raiz, EstiloUI.Hex("0A0F14", 0.82f));
        EstiloUI.Colocar(panel.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -64f), new Vector2(900f, 84f));
        panel.rectTransform.pivot = new Vector2(0.5f, 1f);
        panel.raycastTarget = false;
        panelJefe = panel.gameObject;
        jefeNombre = EstiloUI.CrearTexto("Nombre", panelJefe.transform, "", 24, EstiloUI.RojoAlerta, FontStyle.Bold);
        EstiloUI.Colocar(jefeNombre.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -8f), new Vector2(860f, 30f));
        jefeNombre.rectTransform.pivot = new Vector2(0.5f, 1f);
        Image fondoBarra = EstiloUI.CrearImagen("FondoBarra", panelJefe.transform, EstiloUI.MoradoViral);
        EstiloUI.Colocar(fondoBarra.rectTransform, new Vector2(0.5f, 0f), new Vector2(0f, 12f), new Vector2(860f, 28f));
        fondoBarra.rectTransform.pivot = new Vector2(0.5f, 0f);
        fondoBarra.raycastTarget = false;
        Image relleno = EstiloUI.CrearImagen("Relleno", fondoBarra.transform, EstiloUI.RojoAlerta);
        jefeRelleno = relleno.rectTransform;
        jefeRelleno.anchorMin = Vector2.zero;
        jefeRelleno.anchorMax = Vector2.one;
        jefeRelleno.offsetMin = new Vector2(3f, 3f);
        jefeRelleno.offsetMax = new Vector2(-3f, -3f);
        relleno.raycastTarget = false;
        panelJefe.SetActive(false);
    }

    private void ConstruirVida(Transform raiz)
    {
        Vector2 ancla = new Vector2(0f, 0f);

        Image panel = EstiloUI.CrearImagen("PanelVida", raiz, EstiloUI.Hex("0A0F14", 0.78f));
        EstiloUI.Colocar(panel.rectTransform, ancla, new Vector2(30f, 30f), new Vector2(460f, 96f));
        panel.raycastTarget = false;
        Transform t = panel.transform;

        Image franja = EstiloUI.CrearImagen("Franja", t, EstiloUI.RojoAlerta);
        EstiloUI.Colocar(franja.rectTransform, new Vector2(0f, 0f), Vector2.zero, new Vector2(6f, 96f));
        franja.raycastTarget = false;

        Text etiqueta = EstiloUI.CrearTexto("Etiqueta", t, "REQUIEM-01  //  SEÑALES VITALES", 20,
                                            EstiloUI.TextoApagado, FontStyle.Bold, TextAnchor.MiddleLeft);
        EstiloUI.Colocar(etiqueta.rectTransform, new Vector2(0f, 1f), new Vector2(24f, -10f), new Vector2(420f, 28f));

        Image fondoBarra = EstiloUI.CrearImagen("FondoBarra", t, EstiloUI.MoradoViral);
        EstiloUI.Colocar(fondoBarra.rectTransform, new Vector2(0f, 0f), new Vector2(24f, 16f), new Vector2(412f, 34f));
        fondoBarra.raycastTarget = false;

        imagenVida = EstiloUI.CrearImagen("Relleno", fondoBarra.transform, EstiloUI.VerdeToxico);
        rellenoVida = imagenVida.rectTransform;
        rellenoVida.anchorMin = new Vector2(0f, 0f);
        rellenoVida.anchorMax = new Vector2(1f, 1f);
        rellenoVida.offsetMin = new Vector2(3f, 3f);
        rellenoVida.offsetMax = new Vector2(-3f, -3f);
        imagenVida.raycastTarget = false;

        // El relleno se estira por anclas: el offset ya deja el margen
        textoVida = EstiloUI.CrearTexto("Valor", fondoBarra.transform, "100 / 100", 22, Color.white,
                                        FontStyle.Bold, TextAnchor.MiddleCenter);
        EstiloUI.Estirar(textoVida.rectTransform);
        Shadow sombra = textoVida.gameObject.AddComponent<Shadow>();
        sombra.effectColor = new Color(0f, 0f, 0f, 0.9f);
        sombra.effectDistance = new Vector2(1.5f, -1.5f);
    }

    private void ConstruirArmas(Transform raiz)
    {
        Vector2 ancla = new Vector2(1f, 0f);

        Text ayuda = EstiloUI.CrearTexto("Ayuda", raiz, "[Q] CAMBIAR   [G] TIRAR   [R] RECARGAR   [E] USAR", 18,
                                         EstiloUI.TextoApagado, FontStyle.Normal, TextAnchor.MiddleRight);
        EstiloUI.Colocar(ayuda.rectTransform, ancla, new Vector2(-30f, 142f), new Vector2(600f, 26f));

        textoRecarga = EstiloUI.CrearTexto("Recarga", raiz, "RECARGANDO", 24, EstiloUI.Naranja,
                                           FontStyle.Bold, TextAnchor.MiddleRight);
        EstiloUI.Colocar(textoRecarga.rectTransform, ancla, new Vector2(-30f, 172f), new Vector2(500f, 34f));
        textoRecarga.gameObject.SetActive(false);

        for (int i = 0; i < ranuras.Length; i++)
        {
            VistaRanura v = new VistaRanura();
            float x = -30f - (ranuras.Length - 1 - i) * 340f - (ranuras.Length - 1 - i) * 10f;

            v.marco = EstiloUI.CrearImagen("Ranura" + (i + 1), raiz, EstiloUI.VerdeOliva);
            EstiloUI.Colocar(v.marco.rectTransform, ancla, new Vector2(x, 30f), new Vector2(340f, 96f));
            v.marco.raycastTarget = false;

            Image interior = EstiloUI.CrearImagen("Interior", v.marco.transform, EstiloUI.Hex("0A0F14", 0.92f));
            interior.rectTransform.anchorMin = Vector2.zero;
            interior.rectTransform.anchorMax = Vector2.one;
            interior.rectTransform.offsetMin = new Vector2(3f, 3f);
            interior.rectTransform.offsetMax = new Vector2(-3f, -3f);
            interior.raycastTarget = false;
            Transform t = interior.transform;

            v.tecla = EstiloUI.CrearTexto("Tecla", t, (i + 1).ToString(), 22, EstiloUI.TextoApagado,
                                          FontStyle.Bold, TextAnchor.UpperLeft);
            EstiloUI.Colocar(v.tecla.rectTransform, new Vector2(0f, 1f), new Vector2(10f, -6f), new Vector2(30f, 30f));

            v.icono = EstiloUI.CrearImagen("Icono", t, Color.white);
            EstiloUI.Colocar(v.icono.rectTransform, new Vector2(0f, 0.5f), new Vector2(40f, 0f), new Vector2(110f, 64f));
            v.icono.raycastTarget = false;
            v.icono.enabled = false;

            v.nombre = EstiloUI.CrearTexto("Nombre", t, "VACÍO", 19, EstiloUI.TextoApagado,
                                           FontStyle.Bold, TextAnchor.MiddleLeft);
            EstiloUI.Colocar(v.nombre.rectTransform, new Vector2(0f, 1f), new Vector2(160f, -14f), new Vector2(170f, 30f));
            v.nombre.horizontalOverflow = HorizontalWrapMode.Wrap;

            v.municion = EstiloUI.CrearTexto("Municion", t, "", 34, EstiloUI.Amarillo,
                                             FontStyle.Bold, TextAnchor.MiddleLeft);
            EstiloUI.Colocar(v.municion.rectTransform, new Vector2(0f, 0f), new Vector2(160f, 8f), new Vector2(170f, 44f));

            ranuras[i] = v;
        }
    }

    private void ConstruirCentro(Transform raiz)
    {
        Vector2 ancla = new Vector2(0.5f, 0f);

        fondoInteraccion = EstiloUI.CrearImagen("FondoInteraccion", raiz, EstiloUI.Hex("0A0F14", 0.85f));
        EstiloUI.Colocar(fondoInteraccion.rectTransform, ancla, new Vector2(-380f, 200f), new Vector2(760f, 56f));
        fondoInteraccion.rectTransform.pivot = new Vector2(0f, 0f);
        fondoInteraccion.rectTransform.anchoredPosition = new Vector2(-380f, 200f);
        fondoInteraccion.raycastTarget = false;
        Outline o = fondoInteraccion.gameObject.AddComponent<Outline>();
        o.effectColor = EstiloUI.Hex("39FF14", 0.5f);
        o.effectDistance = new Vector2(2f, -2f);

        textoInteraccion = EstiloUI.CrearTexto("Interaccion", fondoInteraccion.transform, "", 28, EstiloUI.VerdeToxico,
                                               FontStyle.Bold, TextAnchor.MiddleCenter);
        EstiloUI.Estirar(textoInteraccion.rectTransform);
        fondoInteraccion.gameObject.SetActive(false);

        textoMensaje = EstiloUI.CrearTexto("Mensaje", raiz, "", 26, EstiloUI.Amarillo, FontStyle.Bold, TextAnchor.MiddleCenter);
        EstiloUI.Colocar(textoMensaje.rectTransform, ancla, new Vector2(0f, 270f), new Vector2(1200f, 40f));
        textoMensaje.rectTransform.pivot = new Vector2(0.5f, 0f);
        Shadow s = textoMensaje.gameObject.AddComponent<Shadow>();
        s.effectColor = new Color(0f, 0f, 0f, 0.9f);
        s.effectDistance = new Vector2(2f, -2f);
        textoMensaje.gameObject.SetActive(false);
    }
}
