using UnityEngine;

/// <summary>
/// Objetos recolectables del GDD: botiquines y munición.
/// Requiere un Collider2D con "Is Trigger" activado.
/// </summary>
public class Recolectable : MonoBehaviour
{
    public enum Tipo { Botiquin, Municion }

    [SerializeField] private Tipo tipo = Tipo.Botiquin;
    [SerializeField] private int cantidad = 25;

    private void OnTriggerEnter2D(Collider2D otro)
    {
        if (!otro.CompareTag("Player")) return;

        switch (tipo)
        {
            case Tipo.Botiquin:
                Salud salud = otro.GetComponentInParent<Salud>();
                if (salud == null || salud.SaludActual >= salud.SaludMaxima) return; // no se gasta si está lleno
                salud.Curar(cantidad);
                break;

            case Tipo.Municion:
                JugadorDisparo arma = otro.GetComponentInParent<JugadorDisparo>();
                if (arma == null) return;
                arma.AgregarMunicion(cantidad);
                break;
        }

        Destroy(gameObject);
    }
}
