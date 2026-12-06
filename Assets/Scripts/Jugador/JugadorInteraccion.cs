using UnityEngine;

/// <summary>
/// Permite al jugador usar objetos cercanos con la tecla E (cofres, armas en el suelo).
/// Lo añade solo JugadorDisparo, no hay que configurar nada.
/// </summary>
public class JugadorInteraccion : MonoBehaviour
{
    [SerializeField] private float alcance = 1.5f;

    private JugadorDisparo disparo;
    private Salud salud;

    private void Awake()
    {
        disparo = GetComponent<JugadorDisparo>();
        salud = GetComponent<Salud>();
    }

    private void Update()
    {
        if ((salud != null && salud.EstaMuerto) || MenuPausa.EnPausa || GameOverUI.Activo || VictoriaUI.Activo)
        {
            HUDJugador.MostrarInteraccion(null);
            return;
        }

        IInteractuable cercano = BuscarCercano();
        HUDJugador.MostrarInteraccion(cercano != null ? cercano.Texto : null);

        if (cercano != null && Input.GetKeyDown(KeyCode.E)) cercano.Interactuar(disparo);
    }

    private IInteractuable BuscarCercano()
    {
        Collider2D[] cercanos = Physics2D.OverlapCircleAll(transform.position, alcance);
        IInteractuable mejor = null;
        float mejorDist = float.MaxValue;
        foreach (Collider2D c in cercanos)
        {
            IInteractuable obj = c.GetComponentInParent<IInteractuable>();
            if (obj == null || !obj.Disponible) continue;
            float d = ((Vector2)c.transform.position - (Vector2)transform.position).sqrMagnitude;
            if (d < mejorDist) { mejorDist = d; mejor = obj; }
        }
        return mejor;
    }
}
