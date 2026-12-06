using UnityEngine;

/// <summary>
/// Barra de vida flotante sobre un enemigo. Aparece cuando recibe daño y desaparece al morir.
/// La añade Infectado.Awake solo, así que funciona con todos los infectados sin tocar los prefabs.
/// </summary>
public class BarraVidaEnemigo : MonoBehaviour
{
    [SerializeField] private float ancho = 0.9f;
    [SerializeField] private float alto = 0.11f;
    [SerializeField] private float alturaSobreElEnemigo = 0.85f;

    private static Sprite spriteBlanco;

    private Salud salud;
    private Transform raiz;
    private Transform relleno;
    private SpriteRenderer rellenoSr;

    private static Sprite Blanco()
    {
        if (spriteBlanco == null)
        {
            Texture2D tex = new Texture2D(1, 1, TextureFormat.RGBA32, false);
            tex.SetPixel(0, 0, Color.white);
            tex.filterMode = FilterMode.Point;
            tex.Apply();
            // Pivote a la izquierda para poder estirar la barra solo hacia la derecha
            spriteBlanco = Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0f, 0.5f), 1f);
        }
        return spriteBlanco;
    }

    private void Start()
    {
        salud = GetComponent<Salud>();
        if (salud == null) { enabled = false; return; }

        Construir();
        salud.AlCambiarSalud.AddListener(Actualizar);
        Actualizar(salud.SaludActual, salud.SaludMaxima);
    }

    private void OnDestroy()
    {
        if (salud != null) salud.AlCambiarSalud.RemoveListener(Actualizar);
    }

    private void Construir()
    {
        raiz = new GameObject("BarraVida").transform;
        raiz.SetParent(transform, false);

        // Marco oscuro + fondo + relleno (los tres son sprites simples)
        CrearBarra("Marco", new Vector2(-ancho / 2f - 0.03f, 0f), ancho + 0.06f, alto + 0.06f, EstiloUI.Fondo, 20);
        CrearBarra("Fondo", new Vector2(-ancho / 2f, 0f), ancho, alto, EstiloUI.MoradoViral, 21);
        relleno = CrearBarra("Relleno", new Vector2(-ancho / 2f, 0f), ancho, alto, EstiloUI.RojoAlerta, 22);
        rellenoSr = relleno.GetComponent<SpriteRenderer>();
        raiz.gameObject.SetActive(false);
    }

    private Transform CrearBarra(string nombre, Vector2 pos, float w, float h, Color color, int orden)
    {
        GameObject go = new GameObject(nombre);
        go.transform.SetParent(raiz, false);
        go.transform.localPosition = new Vector3(pos.x, pos.y, 0f);
        go.transform.localScale = new Vector3(w, h, 1f);
        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = Blanco();
        sr.color = color;
        sr.sortingOrder = orden;
        return go.transform;
    }

    private void Actualizar(int actual, int maxima)
    {
        if (raiz == null) return;
        bool mostrar = actual > 0 && actual < maxima;
        raiz.gameObject.SetActive(mostrar);
        if (!mostrar) return;

        float t = Mathf.Clamp01(actual / (float)maxima);
        relleno.localScale = new Vector3(ancho * t, alto, 1f);
        // Naranja cuando le queda poca vida, rojo alerta el resto del tiempo
        rellenoSr.color = t > 0.35f ? EstiloUI.RojoAlerta : EstiloUI.Naranja;
    }

    private void LateUpdate()
    {
        if (raiz == null) return;
        // Siempre horizontal, a la misma altura y con tamaño fijo, aunque el enemigo gire o escale
        raiz.rotation = Quaternion.identity;
        Vector3 s = transform.lossyScale;
        float grande = Mathf.Max(1f, s.y); // los enemigos grandes (bruto, jefe) llevan la barra más alta y más ancha
        raiz.localScale = new Vector3(s.x != 0f ? grande / s.x : 1f, s.y != 0f ? 1f / s.y : 1f, 1f);
        raiz.position = transform.position + Vector3.up * alturaSobreElEnemigo * grande;
    }
}
