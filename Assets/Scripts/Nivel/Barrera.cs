using UnityEngine;

/// <summary>
/// Barrera de seguridad que sella un pasillo (misma apariencia que la puerta de la sala del jefe
/// de la Zona 1). Se crea por código: Barrera.Crear(posición, tamaño).
/// </summary>
public class Barrera : MonoBehaviour
{
    public static Barrera Crear(Vector2 posicion, Vector2 tamano, Transform padre = null)
    {
        GameObject go = new GameObject("Barrera");
        if (padre != null) go.transform.SetParent(padre, true);
        go.transform.position = new Vector3(posicion.x, posicion.y, 0f);
        go.transform.localScale = new Vector3(tamano.x, tamano.y, 1f);

        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = Zona1.SpritePuerta();
        sr.sortingOrder = 6;

        BoxCollider2D c = go.AddComponent<BoxCollider2D>();
        c.size = Vector2.one; // el tamaño real lo da la escala

        return go.AddComponent<Barrera>();
    }

    public void Abrir()
    {
        Destroy(gameObject);
    }
}
