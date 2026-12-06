using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Efecto de resaltado de los botones de menú: al pasar el ratón (o seleccionar con teclado)
/// se aclara el fondo, el texto y se alarga la barra de color. No usa el tiempo del juego,
/// así que funciona también con el juego en pausa (Time.timeScale = 0).
/// Lo configura EstiloUI.CrearBoton; no hace falta ponerlo a mano.
/// </summary>
public class BotonTerminal : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, ISelectHandler, IDeselectHandler
{
    private Image fondo;
    private RectTransform barra;
    private Text texto;
    private Outline borde;
    private Color acento;

    public void Configurar(Image fondo, RectTransform barra, Text texto, Outline borde, Color acento)
    {
        this.fondo = fondo;
        this.barra = barra;
        this.texto = texto;
        this.borde = borde;
        this.acento = acento;
        Aplicar(false);
    }

    public void OnPointerEnter(PointerEventData datos) { Aplicar(true); }
    public void OnPointerExit(PointerEventData datos) { Aplicar(false); }
    public void OnSelect(BaseEventData datos) { Aplicar(true); }
    public void OnDeselect(BaseEventData datos) { Aplicar(false); }
    private void OnDisable() { Aplicar(false); }

    private void Aplicar(bool resaltado)
    {
        if (fondo == null) return;

        fondo.color = resaltado ? EstiloUI.VerdeOliva : EstiloUI.GrisAcero;
        texto.color = resaltado ? Color.white : EstiloUI.TextoClaro;
        barra.sizeDelta = new Vector2(resaltado ? 24f : 8f, 0f);

        Color c = acento;
        c.a = resaltado ? 0.9f : 0.35f;
        borde.effectColor = c;
    }
}
