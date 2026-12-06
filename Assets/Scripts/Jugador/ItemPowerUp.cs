using UnityEngine;

public class ItemPowerUp : MonoBehaviour
{
    public GestorPowerUps.TipoPowerUp tipo;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        GestorPowerUps gestor = other.GetComponent<GestorPowerUps>();
        if (gestor != null)
        {
            gestor.ActivarPowerUp(tipo);
            Destroy(gameObject);
        }
    }
}
