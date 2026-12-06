using UnityEngine;

/// <summary>
/// Muestra del Proyecto Génesis (objetivo principal del GDD, sección II-C). El jugador la recoge
/// con E; al hacerlo avisa al director de la Zona 2, que inicia la cuenta atrás de extracción.
/// </summary>
public class MuestraGenesis : MonoBehaviour, IInteractuable
{
    public event System.Action AlRecogerse;

    private bool recogida;
    private SpriteRenderer vial;
    private Vector3 basePos;

    private void Awake()
    {
        // Pedestal (este objeto) + vial flotando encima (hijo)
        SpriteRenderer pedestal = GetComponent<SpriteRenderer>();
        if (pedestal == null) pedestal = gameObject.AddComponent<SpriteRenderer>();
        pedestal.sprite = SpritesProcedurales.Pedestal();
        pedestal.sortingOrder = 3;

        GameObject v = new GameObject("Vial");
        v.transform.SetParent(transform, false);
        v.transform.localPosition = new Vector3(0f, 0.45f, 0f);
        vial = v.AddComponent<SpriteRenderer>();
        vial.sprite = SpritesProcedurales.Muestra();
        vial.sortingOrder = 4;
        basePos = v.transform.localPosition;

        if (GetComponent<Collider2D>() == null)
        {
            BoxCollider2D c = gameObject.AddComponent<BoxCollider2D>();
            c.isTrigger = true;
            c.size = new Vector2(1f, 1.2f);
        }
    }

    private void Update()
    {
        if (vial == null) return;
        vial.transform.localPosition = basePos + Vector3.up * Mathf.Sin(Time.time * 2.5f) * 0.07f;
        Color c = Color.Lerp(Color.white, EstiloUI.VerdeToxico, 0.5f + 0.5f * Mathf.Sin(Time.time * 4f));
        vial.color = c;
    }

    public string Texto => "Recuperar MUESTRA GÉNESIS";
    public bool Disponible => !recogida;

    public void Interactuar(JugadorDisparo jugador)
    {
        if (recogida) return;
        recogida = true;
        if (vial != null) Destroy(vial.gameObject);
        AudioJuego.Reproducir(Sonido.Recoger);
        EstadoPartida.SumarPuntos(1500);
        HUDJugador.Mensaje("Muestra Génesis asegurada  +1500");
        AlRecogerse?.Invoke();
    }
}
