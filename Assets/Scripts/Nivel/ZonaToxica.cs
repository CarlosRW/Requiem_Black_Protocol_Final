using UnityEngine;

/// <summary>
/// Charco de residuo tóxico (obstáculo ambiental de la Zona 2). Daña poco a poco al jugador mientras
/// lo pisa; los infectados son inmunes. Se coloca en un objeto vacío y se escala con su Transform.
/// </summary>
public class ZonaToxica : MonoBehaviour
{
    [SerializeField] private int danioPorTick = 6;
    [SerializeField] private float intervalo = 0.6f;

    private float siguiente;
    private SpriteRenderer sr;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        if (sr == null) sr = gameObject.AddComponent<SpriteRenderer>();
        sr.sprite = SpritesProcedurales.Charco();
        sr.sortingOrder = 1;

        if (GetComponent<Collider2D>() == null)
        {
            BoxCollider2D c = gameObject.AddComponent<BoxCollider2D>();
            c.isTrigger = true;
            c.size = new Vector2(0.8f, 0.8f);
        }
    }

    private void Update()
    {
        // Burbujeo
        if (sr != null)
        {
            Color c = sr.color;
            c.a = 0.85f + Mathf.Sin(Time.time * 4f + transform.position.x) * 0.15f;
            sr.color = c;
        }
    }

    private void OnTriggerStay2D(Collider2D otro)
    {
        if (!otro.CompareTag("Player") || Time.time < siguiente) return;
        Salud salud = otro.GetComponentInParent<Salud>();
        if (salud == null || salud.EstaMuerto) return;
        salud.RecibirDanio(danioPorTick);
        siguiente = Time.time + intervalo;
        HUDJugador.Mensaje("¡Residuo tóxico!");
    }
}
