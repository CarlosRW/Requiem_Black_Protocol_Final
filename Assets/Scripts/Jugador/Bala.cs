using UnityEngine;

/// <summary>
/// Proyectil. Requiere Rigidbody2D (Dynamic, Gravity 0) y un Collider2D marcado como "Is Trigger".
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class Bala : MonoBehaviour
{
    [SerializeField] private float tiempoVida = 2f;

    private int danio;
    private GameObject duenio;

    public void Inicializar(Vector2 direccion, float velocidad, int danio, GameObject duenio, float vida = -1f)
    {
        if (vida > 0f) tiempoVida = vida;
        this.danio = danio;
        this.duenio = duenio;
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.velocity = direccion * velocidad;
        Destroy(gameObject, tiempoVida);
    }

    private void OnTriggerEnter2D(Collider2D otro)
    {
        if (otro.gameObject == duenio || otro.isTrigger) return;

        Salud salud = otro.GetComponentInParent<Salud>();
        if (salud != null && !otro.CompareTag("Player"))
        {
            salud.RecibirDanio(danio, true);
            Infectado infectado = otro.GetComponentInParent<Infectado>();
            if (infectado != null) infectado.Alertar(); // si le disparan, persigue al jugador
        }

        Destroy(gameObject); // también se destruye al chocar con paredes
    }
}
