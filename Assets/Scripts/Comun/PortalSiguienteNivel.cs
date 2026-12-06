using UnityEngine;
using UnityEngine.SceneManagement;

public class PortalSiguienteNivel : MonoBehaviour
{
    public string nombreEscenaSiguiente = "Nivel2";

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            SceneManager.LoadScene(nombreEscenaSiguiente);
        }
    }
}
