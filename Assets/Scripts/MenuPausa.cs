using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Menú de pausa (tecla Esc). El panel se construye por código con el estilo del GDD, así que
/// ya no hace falta armar Canvas, Panel ni botones a mano ni conectar los On Click.
/// Solo necesita este script en un objeto activo de la escena del nivel.
/// Incluye: Continuar, Reiniciar, Menú principal, volumen y recordatorio de controles.
/// </summary>
public class MenuPausa : MonoBehaviour
{
    [Tooltip("Ya no es necesario. Si todavía hay aquí un panel de pausa antiguo hecho a mano, se oculta " +
             "para que no se encime con el nuevo (después puedes borrarlo de la escena).")]
    public GameObject panelPausa;

    public string escenaMenu = "Menu Principal";

    public static bool EnPausa = false;

    private GameObject canvasPausa;

    private void Awake()
    {
        EnPausa = false;
        Time.timeScale = 1f;
        EstiloUI.AplicarVolumenGuardado();

        // Ojo: si el campo apunta a este mismo objeto, no lo desactivamos (se apagaría el script).
        if (panelPausa != null && panelPausa != gameObject) panelPausa.SetActive(false);

        EstiloUI.AsegurarEventSystem();
        Construir();
    }

    private void Update()
    {
        if (GameOverUI.Activo || VictoriaUI.Activo) return;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (EnPausa) Continuar();
            else Pausar();
        }
    }

    public void Pausar()
    {
        if (GameOverUI.Activo || VictoriaUI.Activo) return;
        canvasPausa.SetActive(true);
        Time.timeScale = 0f;
        EnPausa = true;
    }

    public void Continuar()
    {
        canvasPausa.SetActive(false);
        Time.timeScale = 1f;
        EnPausa = false;
    }

    public void Reiniciar()
    {
        // Reinicia la zona con el estado con el que se entró (no cuesta vida)
        EstadoPartida.ReintentarNivel();
    }

    public void IrAlMenu()
    {
        Time.timeScale = 1f;
        EnPausa = false;
        EstadoPartida.IrAlMenu();
    }

    // ---------------------------------------------------------------------------------------

    private void Construir()
    {
        Canvas canvas = EstiloUI.CrearCanvas("UI_Pausa", 100);
        canvasPausa = canvas.gameObject;
        Transform raiz = canvas.transform;

        // Velo oscuro que tapa el juego
        Image velo = EstiloUI.CrearImagen("Velo", raiz, new Color(0.02f, 0.04f, 0.06f, 0.82f));
        EstiloUI.Estirar(velo.rectTransform);

        // Tarjeta central
        Image tarjeta = EstiloUI.CrearImagen("Tarjeta", raiz, EstiloUI.Hex("11171C", 0.97f));
        EstiloUI.Colocar(tarjeta.rectTransform, EstiloUI.Centro, Vector2.zero, new Vector2(780f, 880f));
        Outline contorno = tarjeta.gameObject.AddComponent<Outline>();
        contorno.effectColor = EstiloUI.Hex("39FF14", 0.35f);
        contorno.effectDistance = new Vector2(2f, -2f);
        Transform t = tarjeta.transform;

        // Franja de alerta en el borde superior de la tarjeta
        Image franja = EstiloUI.CrearImagen("FranjaSuperior", t, EstiloUI.RojoAlerta);
        franja.rectTransform.anchorMin = new Vector2(0f, 1f);
        franja.rectTransform.anchorMax = new Vector2(1f, 1f);
        franja.rectTransform.pivot = new Vector2(0.5f, 1f);
        franja.rectTransform.anchoredPosition = Vector2.zero;
        franja.rectTransform.sizeDelta = new Vector2(0f, 8f);
        franja.raycastTarget = false;

        Text titulo = EstiloUI.CrearTexto("Titulo", t, EstiloUI.Espaciar("PAUSA"), 84, Color.white, FontStyle.Bold);
        EstiloUI.Colocar(titulo.rectTransform, EstiloUI.Centro, new Vector2(0f, 350f), new Vector2(700f, 110f));

        Text subtitulo = EstiloUI.CrearTexto("Subtitulo", t, "OPERACIÓN SUSPENDIDA  //  ESPERANDO ÓRDENES",
                                             24, EstiloUI.TextoApagado);
        EstiloUI.Colocar(subtitulo.rectTransform, EstiloUI.Centro, new Vector2(0f, 285f), new Vector2(700f, 40f));

        EstiloUI.CrearLinea("Linea", t, EstiloUI.Hex("39FF14", 0.6f), 560f, 3f, new Vector2(0f, 245f));

        Button continuar = EstiloUI.CrearBoton("BotonContinuar", t, "CONTINUAR", EstiloUI.VerdeToxico, Continuar);
        EstiloUI.Colocar((RectTransform)continuar.transform, EstiloUI.Centro, new Vector2(0f, 165f), new Vector2(560f, 74f));

        Button reiniciar = EstiloUI.CrearBoton("BotonReiniciar", t, "REINICIAR", EstiloUI.Naranja, Reiniciar);
        EstiloUI.Colocar((RectTransform)reiniciar.transform, EstiloUI.Centro, new Vector2(0f, 75f), new Vector2(560f, 74f));

        Button menu = EstiloUI.CrearBoton("BotonMenu", t, "MENÚ PRINCIPAL", EstiloUI.RojoAlerta, IrAlMenu);
        EstiloUI.Colocar((RectTransform)menu.transform, EstiloUI.Centro, new Vector2(0f, -15f), new Vector2(560f, 74f));

        EstiloUI.CrearBloqueOpciones(t, -110f);

        canvasPausa.SetActive(false);
    }
}
