using UnityEngine;

public class DropAleatorioEnemigo : MonoBehaviour
{
    [Header("Probabilidades (0 a 1)")]
    [Range(0f, 1f)] public float probPowerUp = 0.20f;  // 20% Power-up
    [Range(0f, 1f)] public float probMunicion = 0.30f; // 30% Munición
    [Range(0f, 1f)] public float probBotiquin = 0.25f; // 25% Botiquín

    [Header("Prefabs a Soltar")]
    public GameObject[] prefabsPowerUps; // Arrastra los 3 Power-Ups
    public GameObject prefabMunicion;
    public GameObject prefabBotiquin;

    private bool cerrando = false;
    void OnApplicationQuit() => cerrando = true;

    void OnDestroy()
    {
        if (cerrando || !gameObject.scene.isLoaded) return;

        if (EstadisticasJuego.Instancia != null)
            EstadisticasJuego.Instancia.enemigosEliminados++;

        float dado = Random.value;

        if (dado < probPowerUp && prefabsPowerUps != null && prefabsPowerUps.Length > 0)
        {
            GameObject p = prefabsPowerUps[Random.Range(0, prefabsPowerUps.Length)];
            if (p != null) Instantiate(p, transform.position, Quaternion.identity);
        }
        else if (dado < probPowerUp + probMunicion && prefabMunicion != null)
        {
            Instantiate(prefabMunicion, transform.position, Quaternion.identity);
        }
        else if (dado < probPowerUp + probMunicion + probBotiquin && prefabBotiquin != null)
        {
            Instantiate(prefabBotiquin, transform.position, Quaternion.identity);
        }
    }
}
