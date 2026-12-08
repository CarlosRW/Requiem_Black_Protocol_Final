using UnityEngine;

/// <summary>
/// Proyectil. Requiere Rigidbody2D (Dynamic, Gravity 0) y un Collider2D marcado como "Is Trigger".
/// Funciona tanto para balas del jugador como para proyectiles tóxicos del Jefe.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class Bala : MonoBehaviour
{
    [SerializeField] private float tiempoVida = 2f;

    private int danio;
    private GameObject duenio;

    public void Inicializar(Vector2 direccion, float velocidad, int danio, GameObject duenio)
    {
        this.danio = danio;
        this.duenio = duenio;
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.velocity = direccion * velocidad;
        Destroy(gameObject, tiempoVida);
    }

    private void OnTriggerEnter2D(Collider2D otro)
    {
        // Ignora al dueño del disparo (y a sus hijos) o a otros triggers
        if (otro.isTrigger) return;
        if (duenio != null && (otro.gameObject == duenio || otro.transform.IsChildOf(duenio.transform))) return;

        Salud salud = otro.GetComponentInParent<Salud>();
        if (salud != null)
        {
            // Evita fuego amigo entre enemigos si el proyectil viene de un enemigo
            bool duenioEsEnemigo = duenio != null && !duenio.CompareTag("Player");
            bool objetivoEsPlayer = otro.CompareTag("Player") || salud.CompareTag("Player");

            if ((duenioEsEnemigo && objetivoEsPlayer) || (!duenioEsEnemigo && !objetivoEsPlayer))
            {
                salud.RecibirDanio(danio);
                Infectado infectado = otro.GetComponentInParent<Infectado>();
                if (infectado != null) infectado.Alertar();
            }
        }

        Destroy(gameObject); // Se destruye al impactar objetivo o pared
    }
}
