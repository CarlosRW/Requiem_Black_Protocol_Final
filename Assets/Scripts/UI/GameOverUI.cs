using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Pantalla de Game Over ("MISIÓN FALLIDA"). La muestra JugadorMuerte cuando REQUIEM-01 cae.
/// No hace falta ponerla en la escena: JugadorMuerte la crea sola (GameOverUI.Asegurar) y
/// construye toda la interfaz por código, con el estilo del GDD.
/// Opciones: Reintentar (recarga el nivel) y Menú principal.
/// </summary>
public class GameOverUI : MonoBehaviour
{
    public static GameOverUI Instancia { get; private set; }
    public static bool Activo { get; private set; }

    private bool mostrando;

    /// <summary>Crea el objeto GameOverUI en la escena si todavía no existe.</summary>
    public static void Asegurar()
    {
        if (Instancia != null) return;
        new GameObject("GameOverUI").AddComponent<GameOverUI>();
    }

    private void Awake()
    {
        Instancia = this;
        Activo = false;
        mostrando = false;
        EstiloUI.AplicarVolumenGuardado();
    }

    private void OnDestroy()
    {
        if (Instancia == this) Activo = false;
    }

    /// <summary>Muestra el Game Over tras una breve espera (para que se vea caer al jugador).</summary>
    public void Mostrar(float espera)
    {
        if (mostrando) return;
        mostrando = true;
        StartCoroutine(Secuencia(espera));
    }

    private IEnumerator Secuencia(float espera)
    {
        yield return new WaitForSecondsRealtime(espera);

        // Si justo estaba abierta la pausa, la cerramos
        MenuPausa pausa = FindObjectOfType<MenuPausa>();
        if (pausa != null && MenuPausa.EnPausa) pausa.Continuar();

        CanvasGroup grupo = Construir();
        Activo = true;
        Time.timeScale = 0f;

        // Aparición suave (con tiempo real, porque el juego ya está detenido)
        float avance = 0f;
        while (avance < 1f)
        {
            avance += Time.unscaledDeltaTime / 0.8f;
            grupo.alpha = Mathf.Clamp01(avance);
            yield return null;
        }
    }

    /// <summary>
    /// Con vidas: reintenta la zona actual desde su inicio (puntuación y armas de cuando se entró).
    /// Sin vidas: la partida termina y se empieza de nuevo desde la Zona 1.
    /// </summary>
    public void Reintentar()
    {
        Activo = false;
        if (EstadoPartida.Vidas > 0) EstadoPartida.ReintentarNivel();
        else EstadoPartida.ReiniciarPartida();
    }

    public void IrAlMenu()
    {
        Activo = false;
        EstadoPartida.IrAlMenu();
    }

    // ---------------------------------------------------------------------------------------

    private CanvasGroup Construir()
    {
        EstiloUI.AsegurarEventSystem();

        Canvas canvas = EstiloUI.CrearCanvas("UI_GameOver", 110);
        CanvasGroup grupo = canvas.gameObject.AddComponent<CanvasGroup>();
        grupo.alpha = 0f;
        Transform raiz = canvas.transform;

        Image fondo = EstiloUI.CrearImagen("Fondo", raiz, EstiloUI.Hex("14050A", 0.94f));
        EstiloUI.Estirar(fondo.rectTransform);

        // Franjas de alerta arriba y abajo
        CrearFranja(raiz, true);
        CrearFranja(raiz, false);

        // Sistema de vidas: si quedan, es solo una baja y se puede reintentar la zona;
        // si no, la misión ha fallado y la partida empieza de cero.
        bool quedanVidas = EstadoPartida.Vidas > 0;

        Text aviso = EstiloUI.CrearTexto("Aviso", raiz, "[!]  SEÑAL PERDIDA  //  UNIDAD REQUIEM-01", 26,
                                         EstiloUI.Naranja, FontStyle.Bold);
        EstiloUI.Colocar(aviso.rectTransform, EstiloUI.Centro, new Vector2(0f, 300f), new Vector2(1200f, 40f));

        Text titulo = EstiloUI.CrearTexto("Titulo", raiz, quedanVidas ? "UNIDAD CAÍDA" : "MISIÓN FALLIDA", 130,
                                          EstiloUI.RojoAlerta, FontStyle.Bold);
        EstiloUI.Colocar(titulo.rectTransform, EstiloUI.Centro, new Vector2(0f, 190f), new Vector2(1500f, 170f));

        string textoDetalle = quedanVidas
            ? "VIDAS RESTANTES:  " + EstadoPartida.Vidas + "   //   PUNTUACIÓN:  " + EstadoPartida.Puntuacion.ToString("000000")
            : "SIN VIDAS   //   PUNTUACIÓN FINAL:  " + EstadoPartida.Puntuacion.ToString("000000") +
              "   //   RÉCORD:  " + EstadoPartida.Record.ToString("000000");
        Text detalle = EstiloUI.CrearTexto("Detalle", raiz, textoDetalle, 32, EstiloUI.Amarillo);
        EstiloUI.Colocar(detalle.rectTransform, EstiloUI.Centro, new Vector2(0f, 85f), new Vector2(1500f, 50f));

        EstiloUI.CrearLinea("Linea", raiz, EstiloUI.Hex("D90429", 0.8f), 620f, 4f, new Vector2(0f, 35f));

        Text mensaje = EstiloUI.CrearTexto("Mensaje", raiz, quedanVidas
            ? "LA UNIDAD REQUIEM ENVÍA UN NUEVO OPERADOR. LA ZONA SE REINICIA CON EL EQUIPO DE ENTRADA."
            : "EL COMPLEJO SIGUE SELLADO. EL PROTOCOLO NEGRO NECESITA UN NUEVO INTENTO.", 24, EstiloUI.TextoApagado);
        EstiloUI.Colocar(mensaje.rectTransform, EstiloUI.Centro, new Vector2(0f, -5f), new Vector2(1500f, 40f));

        Button reintentar = EstiloUI.CrearBoton("BotonReintentar", raiz,
            quedanVidas ? "REINTENTAR ZONA" : "REINICIAR PARTIDA", EstiloUI.VerdeToxico, Reintentar);
        EstiloUI.Colocar((RectTransform)reintentar.transform, EstiloUI.Centro, new Vector2(0f, -110f), new Vector2(560f, 74f));

        Button menu = EstiloUI.CrearBoton("BotonMenu", raiz, "MENÚ PRINCIPAL", EstiloUI.RojoAlerta, IrAlMenu);
        EstiloUI.Colocar((RectTransform)menu.transform, EstiloUI.Centro, new Vector2(0f, -200f), new Vector2(560f, 74f));

        return grupo;
    }

    private static void CrearFranja(Transform padre, bool arriba)
    {
        Image franja = EstiloUI.CrearImagen(arriba ? "FranjaSuperior" : "FranjaInferior", padre, EstiloUI.RojoAlerta);
        float y = arriba ? 1f : 0f;
        franja.rectTransform.anchorMin = new Vector2(0f, y);
        franja.rectTransform.anchorMax = new Vector2(1f, y);
        franja.rectTransform.pivot = new Vector2(0.5f, y);
        franja.rectTransform.anchoredPosition = Vector2.zero;
        franja.rectTransform.sizeDelta = new Vector2(0f, 12f);
        franja.raycastTarget = false;
    }
}
