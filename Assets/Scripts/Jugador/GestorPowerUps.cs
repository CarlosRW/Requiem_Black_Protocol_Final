using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GestorPowerUps : MonoBehaviour
{
    public enum TipoPowerUp { Ninguno, Velocidad, CadenciaRapida, DisparoTriple }

    [Header("Configuración General")]
    public float duracion = 5f;
    public Bala prefabBala;
    public Transform puntoDisparo;
    public float velocidadBala = 14f;
    public int danioBala = 25;

    [Header("UI de Barra de Tiempo (5s)")]
    public GameObject panelBarraPowerUp;
    public Image barraRelleno;
    public TextMeshProUGUI textoPowerUp;

    private TipoPowerUp activo = TipoPowerUp.Ninguno;
    private float tiempoRestante = 0f;
    private float timerDisparo = 0f;
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        if (panelBarraPowerUp != null) panelBarraPowerUp.SetActive(false);
    }

    public void ActivarPowerUp(TipoPowerUp tipo)
    {
        activo = tipo;
        tiempoRestante = duracion;
        timerDisparo = 0f;
        if (panelBarraPowerUp != null) panelBarraPowerUp.SetActive(true);

        if (textoPowerUp != null)
        {
            switch (tipo)
            {
                case TipoPowerUp.Velocidad: textoPowerUp.text = "ADRENALINA (VELOCIDAD)"; break;
                case TipoPowerUp.CadenciaRapida: textoPowerUp.text = "SOBRECARGA (CADENCIA)"; break;
                case TipoPowerUp.DisparoTriple: textoPowerUp.text = "DISPARO DISPERSO (3X)"; break;
            }
        }
    }

    void FixedUpdate()
    {
        if (activo == TipoPowerUp.Velocidad && rb != null)
            rb.velocity *= 1.55f;
    }

    void Update()
    {
        if (activo == TipoPowerUp.Ninguno) return;

        tiempoRestante -= Time.deltaTime;
        if (barraRelleno != null)
            barraRelleno.fillAmount = Mathf.Clamp01(tiempoRestante / duracion);

        if (timerDisparo > 0f)
            timerDisparo -= Time.deltaTime;

        if (activo == TipoPowerUp.CadenciaRapida && Input.GetMouseButton(0) && timerDisparo <= 0f)
        {
            LanzarBala(0f);
            timerDisparo = 0.09f;
        }
        else if (activo == TipoPowerUp.DisparoTriple && Input.GetMouseButton(0) && timerDisparo <= 0f)
        {
            LanzarBala(-18f);
            LanzarBala(18f);
            timerDisparo = 0.25f;
        }

        if (tiempoRestante <= 0f)
        {
            activo = TipoPowerUp.Ninguno;
            if (panelBarraPowerUp != null) panelBarraPowerUp.SetActive(false);
        }
    }

    void LanzarBala(float anguloExtra)
    {
        if (prefabBala == null || Camera.main == null) return;

        Vector3 origen = puntoDisparo != null ? puntoDisparo.position : transform.position;
        Vector3 mouseWorld = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mouseWorld.z = 0f;

        Vector2 dirBase = (mouseWorld - origen).normalized;
        float angulo = Mathf.Atan2(dirBase.y, dirBase.x) * Mathf.Rad2Deg + anguloExtra;
        Vector2 dirFinal = new Vector2(Mathf.Cos(angulo * Mathf.Deg2Rad), Mathf.Sin(angulo * Mathf.Deg2Rad));

        Bala bala = Instantiate(prefabBala, origen, Quaternion.Euler(0f, 0f, angulo));
        bala.Inicializar(dirFinal, velocidadBala, danioBala, gameObject);
    }
}
