using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using System.Reflection;

public class SistemaCorazonesYDanio : MonoBehaviour
{
    [Header("UI de 5 Corazones")]
    public Image[] corazones;
    public Sprite corazonLleno;
    public Sprite corazonVacio;

    [Header("Efecto de Daño")]
    public Image pantallaRoja;
    public float duracionParpadeo = 0.25f;

    private int saludAnterior = -1;
    private Component compSalud;
    private PropertyInfo propActual;
    private PropertyInfo propMax;
    private FieldInfo campoMax;

    void Start()
    {
        compSalud = GetComponent("Salud");
        if (compSalud != null)
        {
            var t = compSalud.GetType();
            propActual = t.GetProperty("SaludActual") ?? t.GetProperty("Salud") ?? t.GetProperty("VidaActual");
            propMax = t.GetProperty("SaludMaxima") ?? t.GetProperty("MaxSalud");
            campoMax = t.GetField("saludMaxima", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

            // Conectar al evento AlCambiarSalud(int, int) si existe
            var campoEvento = t.GetField("AlCambiarSalud");
            if (campoEvento != null && campoEvento.GetValue(compSalud) is UnityEvent<int, int> evento)
            {
                evento.AddListener(AlRecibirCambioSalud);
            }
        }
    }

    void Update()
    {
        if (compSalud == null || propActual == null) return;

        int actual = System.Convert.ToInt32(propActual.GetValue(compSalud));
        int max = propMax != null ? System.Convert.ToInt32(propMax.GetValue(compSalud))
                : (campoMax != null ? System.Convert.ToInt32(campoMax.GetValue(compSalud)) : 100);

        if (saludAnterior < 0) saludAnterior = actual;
        if (actual != saludAnterior)
        {
            AlRecibirCambioSalud(actual, max);
        }
    }

    public void AlRecibirCambioSalud(int actual, int max)
    {
        if (saludAnterior >= 0 && actual < saludAnterior)
        {
            if (EstadisticasJuego.Instancia != null)
                EstadisticasJuego.Instancia.golpesRecibidos++;

            StopAllCoroutines();
            StartCoroutine(EfectoDanio());
        }
        saludAnterior = actual;
        ActualizarCorazones(actual, max);
    }

    void ActualizarCorazones(int actual, int max)
    {
        if (corazones == null || corazones.Length == 0) return;

        float porcentaje = Mathf.Clamp01(actual / (float)Mathf.Max(1, max));
        int corazonesActivos = Mathf.CeilToInt(porcentaje * corazones.Length);

        for (int i = 0; i < corazones.Length; i++)
        {
            if (corazones[i] == null) continue;
            bool encendido = i < corazonesActivos;

            if (corazonLleno != null && corazonVacio != null)
                corazones[i].sprite = encendido ? corazonLleno : corazonVacio;
            else
                corazones[i].color = encendido ? Color.white : new Color(0.15f, 0.15f, 0.15f, 0.35f);
        }
    }

    IEnumerator EfectoDanio()
    {
        SpriteRenderer sr = GetComponentInChildren<SpriteRenderer>();
        if (sr != null) sr.color = Color.red;
        if (pantallaRoja != null) pantallaRoja.color = new Color(1f, 0f, 0f, 0.4f);

        yield return new WaitForSeconds(duracionParpadeo);

        if (sr != null) sr.color = Color.white;
        if (pantallaRoja != null) pantallaRoja.color = new Color(1f, 0f, 0f, 0f);
    }

}
