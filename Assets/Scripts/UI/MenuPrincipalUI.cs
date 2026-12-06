using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Menú principal de REQUIEM: BLACK PROTOCOL (GDD, sección VII-A): Iniciar misión, Opciones y Salir.
/// Construye toda la interfaz por código con el estilo del GDD (terminal militar), por eso no se
/// desordena al cambiar de resolución en el .exe: el Canvas escala desde 1920x1080.
/// Solo necesita este script en un objeto de la escena "Menu Principal".
/// </summary>
public class MenuPrincipalUI : MonoBehaviour
{
    [Tooltip("Nombre EXACTO de la escena del juego (debe estar en File > Build Settings).")]
    [SerializeField] private string escenaJuego = "NivelPrueba";

    private GameObject panelPrincipal;
    private GameObject panelOpciones;
    private Text alerta;

    private void Awake()
    {
        Time.timeScale = 1f;
        MenuPausa.EnPausa = false;
        EstiloUI.AplicarVolumenGuardado();
        EstiloUI.AsegurarEventSystem();
        Construir();
    }

    private void Update()
    {
        // Indicador de alerta parpadeante
        if (alerta != null)
        {
            Color c = alerta.color;
            c.a = 0.35f + 0.65f * Mathf.PingPong(Time.unscaledTime * 1.1f, 1f);
            alerta.color = c;
        }
    }

    public void Comenzar()
    {
        Time.timeScale = 1f;
        EstadoPartida.NuevaPartida(); // puntuación a 0 y 3 vidas
        SceneManager.LoadScene(escenaJuego);
    }

    public void AbrirOpciones()
    {
        panelPrincipal.SetActive(false);
        panelOpciones.SetActive(true);
    }

    public void CerrarOpciones()
    {
        panelOpciones.SetActive(false);
        panelPrincipal.SetActive(true);
    }

    public void Salir()
    {
        Debug.Log("Saliendo del juego");
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    // ---------------------------------------------------------------------------------------

    private void Construir()
    {
        Canvas canvas = EstiloUI.CrearCanvas("UI_MenuPrincipal", 0);
        Transform raiz = canvas.transform;

        Image fondo = EstiloUI.CrearImagen("Fondo", raiz, EstiloUI.Fondo);
        EstiloUI.Estirar(fondo.rectTransform);

        // Franja azul metálica en la parte baja para dar profundidad
        Image base_ = EstiloUI.CrearImagen("BandaInferior", raiz, EstiloUI.AzulMetalico);
        base_.rectTransform.anchorMin = new Vector2(0f, 0f);
        base_.rectTransform.anchorMax = new Vector2(1f, 0f);
        base_.rectTransform.pivot = new Vector2(0.5f, 0f);
        base_.rectTransform.anchoredPosition = Vector2.zero;
        base_.rectTransform.sizeDelta = new Vector2(0f, 120f);
        base_.raycastTarget = false;

        panelPrincipal = CrearPanel("PanelPrincipal", raiz);
        panelOpciones = CrearPanel("PanelOpciones", raiz);

        ConstruirPrincipal(panelPrincipal.transform);
        ConstruirOpciones(panelOpciones.transform);
        panelOpciones.SetActive(false);
    }

    private static GameObject CrearPanel(string nombre, Transform padre)
    {
        GameObject go = new GameObject(nombre, typeof(RectTransform));
        go.transform.SetParent(padre, false);
        EstiloUI.Estirar((RectTransform)go.transform);
        return go;
    }

    private void ConstruirPrincipal(Transform t)
    {
        alerta = EstiloUI.CrearTexto("Alerta", t, "[!]  SEÑAL DE CONTENCIÓN INESTABLE", 26,
                                     EstiloUI.Naranja, FontStyle.Bold, TextAnchor.MiddleLeft);
        EstiloUI.Colocar(alerta.rectTransform, new Vector2(0f, 1f), new Vector2(60f, -50f), new Vector2(900f, 40f));

        Text acceso = EstiloUI.CrearTexto("Acceso", t, "PROJECT REQUIEM", 22,
                                          EstiloUI.TextoApagado, FontStyle.Normal, TextAnchor.MiddleRight);
        EstiloUI.Colocar(acceso.rectTransform, new Vector2(1f, 1f), new Vector2(-60f, -50f), new Vector2(900f, 40f));

        Text titulo = EstiloUI.CrearTexto("Titulo", t, "REQUIEM", 170, Color.white, FontStyle.Bold);
        EstiloUI.Colocar(titulo.rectTransform, EstiloUI.Centro, new Vector2(0f, 270f), new Vector2(1500f, 200f));

        Text subtitulo = EstiloUI.CrearTexto("Subtitulo", t, EstiloUI.Espaciar("BLACK PROTOCOL"), 62,
                                             EstiloUI.RojoAlerta, FontStyle.Bold);
        EstiloUI.Colocar(subtitulo.rectTransform, EstiloUI.Centro, new Vector2(0f, 140f), new Vector2(1500f, 90f));

        EstiloUI.CrearLinea("Linea", t, EstiloUI.RojoAlerta, 620f, 4f, new Vector2(0f, 85f));

        Text lema = EstiloUI.CrearTexto("Lema", t, "SUPERVIVENCIA  //  TERROR BIOLÓGICO  //  COMPLEJO SUBTERRÁNEO", 24,
                                        EstiloUI.TextoApagado);
        EstiloUI.Colocar(lema.rectTransform, EstiloUI.Centro, new Vector2(0f, 45f), new Vector2(1500f, 40f));

        Button iniciar = EstiloUI.CrearBoton("BotonIniciar", t, "INICIAR MISIÓN", EstiloUI.VerdeToxico, Comenzar);
        EstiloUI.Colocar((RectTransform)iniciar.transform, EstiloUI.Centro, new Vector2(0f, -50f), new Vector2(560f, 74f));

        Button opciones = EstiloUI.CrearBoton("BotonOpciones", t, "OPCIONES", EstiloUI.Naranja, AbrirOpciones);
        EstiloUI.Colocar((RectTransform)opciones.transform, EstiloUI.Centro, new Vector2(0f, -140f), new Vector2(560f, 74f));

        Button salir = EstiloUI.CrearBoton("BotonSalir", t, "SALIR", EstiloUI.RojoAlerta, Salir);
        EstiloUI.Colocar((RectTransform)salir.transform, EstiloUI.Centro, new Vector2(0f, -230f), new Vector2(560f, 74f));

        Text record = EstiloUI.CrearTexto("Record", t, "RÉCORD:   " + EstadoPartida.Record.ToString("000000"), 24,
                                          EstiloUI.Amarillo, FontStyle.Bold);
        EstiloUI.Colocar(record.rectTransform, EstiloUI.Centro, new Vector2(0f, -310f), new Vector2(900f, 36f));

        Text pie = EstiloUI.CrearTexto("Pie", t, "v1.0  //  2 ZONAS  //  ESTRUCTURA Y ARQUITECTURA DE VIDEOJUEGOS", 20,
                                       EstiloUI.TextoApagado);
        EstiloUI.Colocar(pie.rectTransform, new Vector2(0.5f, 0f), new Vector2(0f, 40f), new Vector2(1500f, 36f));
    }

    private void ConstruirOpciones(Transform t)
    {
        Text titulo = EstiloUI.CrearTexto("Titulo", t, EstiloUI.Espaciar("OPCIONES"), 72, Color.white, FontStyle.Bold);
        EstiloUI.Colocar(titulo.rectTransform, EstiloUI.Centro, new Vector2(0f, 300f), new Vector2(1200f, 100f));

        EstiloUI.CrearLinea("Linea", t, EstiloUI.Hex("39FF14", 0.6f), 560f, 3f, new Vector2(0f, 235f));

        EstiloUI.CrearBloqueOpciones(t, 120f);

        Button volver = EstiloUI.CrearBoton("BotonVolver", t, "VOLVER", EstiloUI.VerdeToxico, CerrarOpciones);
        EstiloUI.Colocar((RectTransform)volver.transform, EstiloUI.Centro, new Vector2(0f, -260f), new Vector2(560f, 74f));
    }
}
