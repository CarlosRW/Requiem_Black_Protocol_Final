using UnityEngine;

public enum TipoInfectado { Normal, Corredor, Bruto }

/// <summary>
/// Las tres variantes de infectado que definió el equipo en la Zona 1 (mismos valores que los
/// overrides de "Corredor (N1)" y "Bruto (N1)" en la escena NivelPrueba), para poder crearlas por
/// código en otros niveles sin copiar números a mano.
///   Normal:   75 de vida, velocidad 2.5, daño 10
///   Corredor: 45 de vida, velocidad 4,   daño 8,  más pequeño y naranja
///   Bruto:    220 de vida, velocidad 1.6, daño 22, más grande y morado
/// </summary>
public static class VariantesInfectado
{
    /// <summary>
    /// Ajusta un Infectado recién instanciado (o colocado en el Editor) a la variante pedida.
    /// multiplicadorVida permite subir la dificultad en niveles posteriores.
    /// </summary>
    public static void Aplicar(GameObject go, TipoInfectado tipo, float multiplicadorVida = 1f)
    {
        Infectado inf = go.GetComponent<Infectado>();
        Salud salud = go.GetComponent<Salud>();
        if (inf == null || salud == null) return;

        float escala; int vida; Color color;
        switch (tipo)
        {
            case TipoInfectado.Corredor:
                escala = 0.85f; vida = 45; color = new Color(1f, 0.7f, 0.3f);
                inf.AjustarVariante(4f, 8, 8f, 0.6f);
                go.name = "Corredor";
                break;
            case TipoInfectado.Bruto:
                escala = 1.5f; vida = 220; color = new Color(0.8f, 0.5f, 0.95f);
                inf.AjustarVariante(1.6f, 22, 5f, 1.3f);
                go.name = "Bruto";
                break;
            default:
                escala = 1f; vida = 75; color = Color.white;
                go.name = "Infectado";
                break;
        }

        go.transform.localScale = Vector3.one * escala;
        salud.ConfigurarMaxima(Mathf.RoundToInt(vida * multiplicadorVida));

        SpriteRenderer sr = go.GetComponentInChildren<SpriteRenderer>();
        if (sr != null) sr.color = color;
        if (Application.isPlaying) salud.FijarColorBase(color);

        // Mismos ajustes físicos que los infectados colocados en la Zona 1
        CircleCollider2D col = go.GetComponent<CircleCollider2D>();
        if (col != null) col.offset = new Vector2(0f, -0.2f);
        Rigidbody2D rb = go.GetComponent<Rigidbody2D>();
        if (rb != null) rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
    }

    /// <summary>Crea un infectado de la variante indicada en una posición.</summary>
    public static GameObject Crear(GameObject prefab, TipoInfectado tipo, Vector2 posicion, float multiplicadorVida = 1f)
    {
        if (prefab == null) return null;
        GameObject go = Object.Instantiate(prefab, posicion, Quaternion.identity);
        Aplicar(go, tipo, multiplicadorVida);
        return go;
    }
}
