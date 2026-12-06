using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Pantalla de victoria ("MISIÓN CUMPLIDA"). Aparece al usar el ascensor de extracción de la Zona 2.
/// Igual que GameOverUI, se construye por código con el estilo del GDD; no hace falta ponerla en la escena.
/// Muestra puntuación final, bajas, tiempo y récord. Opciones: Jugar de nuevo y Menú principal.
/// </summary>
public class VictoriaUI : MonoBehaviour
{
    public static bool Activo { get; private set; }
    private static VictoriaUI instancia;

    public static void Mostrar()
    {
        if (instancia != null) return;
        instancia = new GameObject("VictoriaUI").AddComponent<VictoriaUI>();
        instancia.StartCoroutine(instancia.Secuencia());
    }

    private void OnDestroy()
    {
        if (instancia == this) { instancia = null; Activo = false; }
    }

    private IEnumerator Secuencia()
    {
        int recordAnterior = EstadoPartida.Record;
        EstadoPartida.RegistrarVictoria();
        bool nuevoRecord = EstadoPartida.Puntuacion > recordAnterior;

        // Si justo estaba abierta la pausa, la cerramos
        MenuPausa pausa = FindObjectOfType<MenuPausa>();
        if (pausa != null && MenuPausa.EnPausa) pausa.Continuar();

        Activo = true;
        Time.timeScale = 0f; // el juego se detiene: ningún infectado puede atacar ya
        AudioJuego.Musica(Pista.Victoria);
        AudioJuego.Reproducir(Sonido.Victoria);
        HUDJugador.Banner("EXTRACCIÓN COMPLETADA", "REQUIEM-01 ABANDONA EL COMPLEJO", EstiloUI.VerdeToxico, 1.5f);
        yield return new WaitForSecondsRealtime(1.2f);

        CanvasGroup grupo = Construir(nuevoRecord);

        float avance = 0f;
        while (avance < 1f)
        {
            avance += Time.unscaledDeltaTime / 0.8f;
            grupo.alpha = Mathf.Clamp01(avance);
            yield return null;
        }
    }

    public void JugarDeNuevo()
    {
        Activo = false;
        EstadoPartida.ReiniciarPartida();
    }

    public void IrAlMenu()
    {
        Activo = false;
        EstadoPartida.IrAlMenu();
    }

    // ---------------------------------------------------------------------------------------

    private CanvasGroup Construir(bool nuevoRecord)
    {
        EstiloUI.AsegurarEventSystem();

        Canvas canvas = EstiloUI.CrearCanvas("UI_Victoria", 120);
        CanvasGroup grupo = canvas.gameObject.AddComponent<CanvasGroup>();
        grupo.alpha = 0f;
        Transform raiz = canvas.transform;

        Image fondo = EstiloUI.CrearImagen("Fondo", raiz, EstiloUI.Hex("06120A", 0.95f));
        EstiloUI.Estirar(fondo.rectTransform);
        CrearFranja(raiz, true);
        CrearFranja(raiz, false);

        Text aviso = EstiloUI.CrearTexto("Aviso", raiz, "[OK]  PROTOCOLO NEGRO  //  OPERACIÓN FINALIZADA", 26,
                                         EstiloUI.Naranja, FontStyle.Bold);
        EstiloUI.Colocar(aviso.rectTransform, EstiloUI.Centro, new Vector2(0f, 330f), new Vector2(1200f, 40f));

        Text titulo = EstiloUI.CrearTexto("Titulo", raiz, "MISIÓN CUMPLIDA", 124, EstiloUI.VerdeToxico, FontStyle.Bold);
        EstiloUI.Colocar(titulo.rectTransform, EstiloUI.Centro, new Vector2(0f, 220f), new Vector2(1600f, 160f));

        Text detalle = EstiloUI.CrearTexto("Detalle", raiz, "MUESTRA GÉNESIS ENTREGADA A PROSPERIA CORPORATION", 30,
                                           EstiloUI.Amarillo);
        EstiloUI.Colocar(detalle.rectTransform, EstiloUI.Centro, new Vector2(0f, 120f), new Vector2(1500f, 50f));

        EstiloUI.CrearLinea("Linea", raiz, EstiloUI.Hex("39FF14", 0.7f), 620f, 4f, new Vector2(0f, 80f));

        string estadisticas =
            "PUNTUACIÓN FINAL:   " + EstadoPartida.Puntuacion.ToString("000000") + "\n" +
            "INFECTADOS ELIMINADOS:   " + EstadoPartida.Bajas + "\n" +
            "VIDAS RESTANTES:   " + EstadoPartida.Vidas + "   (+" + (EstadoPartida.Vidas * 500) + ")\n" +
            "TIEMPO DE MISIÓN:   " + EstadoPartida.FormatoTiempo(EstadoPartida.TiempoJugado);
        Text stats = EstiloUI.CrearTexto("Estadisticas", raiz, estadisticas, 30, EstiloUI.TextoClaro, FontStyle.Bold);
        stats.lineSpacing = 1.3f;
        EstiloUI.Colocar(stats.rectTransform, EstiloUI.Centro, new Vector2(0f, -15f), new Vector2(1200f, 180f));

        Text record = EstiloUI.CrearTexto("Record", raiz,
            nuevoRecord ? "¡NUEVO RÉCORD!" : "RÉCORD:   " + EstadoPartida.Record.ToString("000000"),
            26, nuevoRecord ? EstiloUI.VerdeToxico : EstiloUI.TextoApagado, FontStyle.Bold);
        EstiloUI.Colocar(record.rectTransform, EstiloUI.Centro, new Vector2(0f, -125f), new Vector2(1200f, 40f));

        Button otra = EstiloUI.CrearBoton("BotonJugarDeNuevo", raiz, "JUGAR DE NUEVO", EstiloUI.VerdeToxico, JugarDeNuevo);
        EstiloUI.Colocar((RectTransform)otra.transform, EstiloUI.Centro, new Vector2(0f, -215f), new Vector2(560f, 74f));

        Button menu = EstiloUI.CrearBoton("BotonMenu", raiz, "MENÚ PRINCIPAL", EstiloUI.RojoAlerta, IrAlMenu);
        EstiloUI.Colocar((RectTransform)menu.transform, EstiloUI.Centro, new Vector2(0f, -305f), new Vector2(560f, 74f));

        return grupo;
    }

    private static void CrearFranja(Transform padre, bool arriba)
    {
        Image franja = EstiloUI.CrearImagen(arriba ? "FranjaSuperior" : "FranjaInferior", padre, EstiloUI.VerdeToxico);
        float y = arriba ? 1f : 0f;
        franja.rectTransform.anchorMin = new Vector2(0f, y);
        franja.rectTransform.anchorMax = new Vector2(1f, y);
        franja.rectTransform.pivot = new Vector2(0.5f, y);
        franja.rectTransform.anchoredPosition = Vector2.zero;
        franja.rectTransform.sizeDelta = new Vector2(0f, 12f);
        franja.raycastTarget = false;
    }
}
