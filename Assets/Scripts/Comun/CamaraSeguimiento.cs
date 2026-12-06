using UnityEngine;

/// <summary>
/// Cámara que sigue suavemente al jugador. Ponerlo en la Main Camera.
/// (Si prefieres, puedes usar Cinemachine en su lugar.)
/// </summary>
public class CamaraSeguimiento : MonoBehaviour
{
    [SerializeField] private Transform objetivo;
    [SerializeField] private float suavizado = 8f;

    private void LateUpdate()
    {
        if (objetivo == null) return;
        Vector3 destino = new Vector3(objetivo.position.x, objetivo.position.y, transform.position.z);
        transform.position = Vector3.Lerp(transform.position, destino, suavizado * Time.deltaTime);
    }
}
