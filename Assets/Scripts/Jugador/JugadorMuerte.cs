using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Qué pasa cuando REQUIEM-01 muere: desactiva controles y reinicia la escena (run perdida).
/// Conectar Salud.AlMorir -> JugadorMuerte.Morir en el Inspector (o se conecta solo en Awake).
/// </summary>
public class JugadorMuerte : MonoBehaviour
{
    [SerializeField] private float esperaAntesDeReiniciar = 2f;

    private void Awake()
    {
        Salud salud = GetComponent<Salud>();
        if (salud != null) salud.AlMorir.AddListener(Morir);
    }

    public void Morir()
    {
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null) rb.velocity = Vector2.zero;
        Debug.Log("REQUIEM-01 caído. Misión fallida.");
        Invoke(nameof(Reiniciar), esperaAntesDeReiniciar);
    }

    private void Reiniciar()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
