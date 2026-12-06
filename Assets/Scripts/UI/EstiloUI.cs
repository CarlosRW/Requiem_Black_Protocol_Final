using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Estilo visual común de todos los menús (GDD, secciones V y VII): estética de terminal de
/// monitoreo militar con la paleta del juego. Los menús (principal, pausa y Game Over) se
/// construyen por código con estas funciones, así los tres se ven consistentes.
/// Usa UI clásica (Canvas + Image + Text), igual que HUDJugador.
/// </summary>
public static class EstiloUI
{
    // ---------- Paleta (GDD, sección V) ----------
    public static readonly Color Fondo = Hex("0A0F14");
    public static readonly Color AzulMetalico = Hex("0D1B2A");
    public static readonly Color GrisAcero = Hex("1F2421");
    public static readonly Color VerdeOliva = Hex("2B3A2D");
    public static readonly Color RojoAlerta = Hex("D90429");
    public static readonly Color Naranja = Hex("F77F00");
    public static readonly Color Amarillo = Hex("E0A96D");
    public static readonly Color VerdeToxico = Hex("39FF14");
    public static readonly Color MoradoViral = Hex("4A0E17");
    public static readonly Color TextoClaro = Hex("E6EDF3");
    public static readonly Color TextoApagado = Hex("8B98A5");

    public static readonly Vector2 Centro = new Vector2(0.5f, 0.5f);

    private const string ClaveVolumen = "requiem_volumen";
    private static Font fuente;

    public static Color Hex(string hex, float alfa = 1f)
    {
        Color c;
        if (!ColorUtility.TryParseHtmlString("#" + hex, out c)) c = Color.magenta;
        c.a = alfa;
        return c;
    }

    /// <summary>Convierte "MISION" en "M I S I O N" para dar aire a los títulos.</summary>
    public static string Espaciar(string texto)
    {
        System.Text.StringBuilder sb = new System.Text.StringBuilder();
        for (int i = 0; i < texto.Length; i++)
        {
            sb.Append(texto[i]);
            if (i < texto.Length - 1) sb.Append(texto[i] == ' ' ? "  " : " ");
        }
        return sb.ToString();
    }

    // ---------- Fuente ----------
    public static Font Fuente
    {
        get
        {
            if (fuente != null) return fuente;
            fuente = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (fuente == null) fuente = Font.CreateDynamicFontFromOSFont("Arial", 32);
            return fuente;
        }
    }

    // ---------- Volumen (se guarda entre partidas) ----------
    public static float Volumen
    {
        get { return PlayerPrefs.GetFloat(ClaveVolumen, 1f); }
        set
        {
            float v = Mathf.Clamp01(value);
            PlayerPrefs.SetFloat(ClaveVolumen, v);
            AudioListener.volume = v;
        }
    }

    public static void AplicarVolumenGuardado()
    {
        AudioListener.volume = Volumen;
    }

    // ---------- Construcción de elementos ----------
    public static void AsegurarEventSystem()
    {
        if (UnityEngine.Object.FindObjectOfType<EventSystem>() != null) return;
        new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
    }

    public static Canvas CrearCanvas(string nombre, int orden)
    {
        GameObject go = new GameObject(nombre, typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = go.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = orden;

        CanvasScaler escala = go.GetComponent<CanvasScaler>();
        escala.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        escala.referenceResolution = new Vector2(1920f, 1080f);
        escala.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        escala.matchWidthOrHeight = 0.5f;
        return canvas;
    }

    public static Image CrearImagen(string nombre, Transform padre, Color color)
    {
        GameObject go = new GameObject(nombre, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        go.transform.SetParent(padre, false);
        Image imagen = go.GetComponent<Image>();
        imagen.color = color;
        return imagen;
    }

    public static Text CrearTexto(string nombre, Transform padre, string contenido, int tamano, Color color,
                                  FontStyle estilo = FontStyle.Normal, TextAnchor alineacion = TextAnchor.MiddleCenter)
    {
        GameObject go = new GameObject(nombre, typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
        go.transform.SetParent(padre, false);
        Text texto = go.GetComponent<Text>();
        texto.font = Fuente;
        texto.text = contenido;
        texto.fontSize = tamano;
        texto.color = color;
        texto.fontStyle = estilo;
        texto.alignment = alineacion;
        texto.horizontalOverflow = HorizontalWrapMode.Overflow;
        texto.verticalOverflow = VerticalWrapMode.Overflow;
        texto.raycastTarget = false;
        return texto;
    }

    /// <summary>Estira un elemento para que ocupe todo su padre.</summary>
    public static void Estirar(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    /// <summary>Coloca un elemento anclado a un punto (0..1) con posición y tamaño en píxeles de referencia.</summary>
    public static void Colocar(RectTransform rt, Vector2 ancla, Vector2 posicion, Vector2 tamano)
    {
        rt.anchorMin = ancla;
        rt.anchorMax = ancla;
        rt.pivot = ancla;
        rt.anchoredPosition = posicion;
        rt.sizeDelta = tamano;
    }

    /// <summary>Línea decorativa horizontal.</summary>
    public static Image CrearLinea(string nombre, Transform padre, Color color, float ancho, float alto, Vector2 posicion)
    {
        Image linea = CrearImagen(nombre, padre, color);
        Colocar(linea.rectTransform, Centro, posicion, new Vector2(ancho, alto));
        linea.raycastTarget = false;
        return linea;
    }

    /// <summary>Botón estilo terminal: fondo oscuro, barra de color a la izquierda que se alarga al resaltar.</summary>
    public static Button CrearBoton(string nombre, Transform padre, string etiqueta, Color acento, UnityAction alPulsar)
    {
        GameObject go = new GameObject(nombre, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        go.transform.SetParent(padre, false);
        ((RectTransform)go.transform).sizeDelta = new Vector2(560f, 74f);

        Image fondo = go.GetComponent<Image>();
        fondo.color = GrisAcero;

        Outline borde = go.AddComponent<Outline>();
        borde.effectDistance = new Vector2(2f, -2f);

        Image barra = CrearImagen("Barra", go.transform, acento);
        RectTransform barraRect = barra.rectTransform;
        barraRect.anchorMin = new Vector2(0f, 0f);
        barraRect.anchorMax = new Vector2(0f, 1f);
        barraRect.pivot = new Vector2(0f, 0.5f);
        barraRect.anchoredPosition = Vector2.zero;
        barraRect.sizeDelta = new Vector2(8f, 0f);
        barra.raycastTarget = false;

        Text texto = CrearTexto("Texto", go.transform, etiqueta, 34, TextoClaro, FontStyle.Bold);
        Estirar(texto.rectTransform);

        Button boton = go.GetComponent<Button>();
        boton.targetGraphic = fondo;
        boton.transition = Selectable.Transition.None;
        boton.onClick.AddListener(() => AudioJuego.Reproducir(Sonido.Interfaz));
        if (alPulsar != null) boton.onClick.AddListener(alPulsar);

        BotonTerminal visual = go.AddComponent<BotonTerminal>();
        visual.Configurar(fondo, barraRect, texto, borde, acento);
        return boton;
    }

    /// <summary>Slider horizontal sencillo (pista oscura + relleno de color + tirador).</summary>
    public static Slider CrearSlider(string nombre, Transform padre, Vector2 tamano, Color acento, float valorInicial)
    {
        GameObject go = new GameObject(nombre, typeof(RectTransform), typeof(Slider));
        go.transform.SetParent(padre, false);
        ((RectTransform)go.transform).sizeDelta = tamano;

        Image pista = CrearImagen("Pista", go.transform, GrisAcero);
        RectTransform pistaRect = pista.rectTransform;
        pistaRect.anchorMin = new Vector2(0f, 0.35f);
        pistaRect.anchorMax = new Vector2(1f, 0.65f);
        pistaRect.offsetMin = Vector2.zero;
        pistaRect.offsetMax = Vector2.zero;

        GameObject areaRelleno = new GameObject("AreaRelleno", typeof(RectTransform));
        areaRelleno.transform.SetParent(go.transform, false);
        RectTransform areaRect = (RectTransform)areaRelleno.transform;
        areaRect.anchorMin = new Vector2(0f, 0.35f);
        areaRect.anchorMax = new Vector2(1f, 0.65f);
        areaRect.offsetMin = Vector2.zero;
        areaRect.offsetMax = Vector2.zero;

        Image relleno = CrearImagen("Relleno", areaRelleno.transform, acento);
        relleno.rectTransform.anchorMin = Vector2.zero;
        relleno.rectTransform.anchorMax = Vector2.one;
        relleno.rectTransform.offsetMin = Vector2.zero;
        relleno.rectTransform.offsetMax = Vector2.zero;

        GameObject areaTirador = new GameObject("AreaTirador", typeof(RectTransform));
        areaTirador.transform.SetParent(go.transform, false);
        RectTransform areaTiradorRect = (RectTransform)areaTirador.transform;
        areaTiradorRect.anchorMin = Vector2.zero;
        areaTiradorRect.anchorMax = Vector2.one;
        areaTiradorRect.offsetMin = new Vector2(12f, 0f);
        areaTiradorRect.offsetMax = new Vector2(-12f, 0f);

        Image tirador = CrearImagen("Tirador", areaTirador.transform, TextoClaro);
        tirador.rectTransform.sizeDelta = new Vector2(24f, 0f);

        Slider slider = go.GetComponent<Slider>();
        slider.fillRect = relleno.rectTransform;
        slider.handleRect = tirador.rectTransform;
        slider.targetGraphic = tirador;
        slider.direction = Slider.Direction.LeftToRight;
        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.value = valorInicial;
        return slider;
    }

    /// <summary>
    /// Bloque de opciones: volumen (slider) + recordatorio de controles.
    /// Se usa en el menú principal (Opciones) y en el menú de pausa (GDD, sección VII-A).
    /// </summary>
    public static void CrearBloqueOpciones(Transform padre, float yBase)
    {
        Text etiqueta = CrearTexto("EtiquetaVolumen", padre, "", 26, TextoClaro, FontStyle.Bold);
        Colocar(etiqueta.rectTransform, Centro, new Vector2(0f, yBase), new Vector2(560f, 40f));

        Slider slider = CrearSlider("Volumen", padre, new Vector2(560f, 40f), VerdeToxico, Volumen);
        Colocar((RectTransform)slider.transform, Centro, new Vector2(0f, yBase - 46f), new Vector2(560f, 40f));

        UnityAction<float> actualizar = delegate (float v)
        {
            Volumen = v;
            etiqueta.text = "VOLUMEN   " + Mathf.RoundToInt(v * 100f) + "%";
        };
        slider.onValueChanged.AddListener(actualizar);
        actualizar(slider.value);

        Text controles = CrearTexto("Controles", padre,
            "MOVER:   W A S D  /  FLECHAS\nAPUNTAR:   RATÓN      DISPARAR:   CLIC IZQUIERDO\nRECARGAR:   R      USAR / RECOGER:   E\nCAMBIAR ARMA:   Q  /  1  /  2      TIRAR ARMA:   G\nPAUSA:   ESC",
            22, TextoApagado, FontStyle.Normal);
        controles.lineSpacing = 1.25f;
        Colocar(controles.rectTransform, Centro, new Vector2(0f, yBase - 190f), new Vector2(560f, 170f));
    }
}
