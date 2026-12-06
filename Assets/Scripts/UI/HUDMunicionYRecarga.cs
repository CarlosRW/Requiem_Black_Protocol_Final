using UnityEngine;
using TMPro;
using System.Reflection;

public class HUDMunicionYRecarga : MonoBehaviour
{
    [Header("Referencias UI")]
    public TextMeshProUGUI textoMunicion;
    public TextMeshProUGUI textoRecargando;

    private JugadorDisparo disparo;
    private FieldInfo campoRecargando;

    void Start()
    {
        disparo = GetComponent<JugadorDisparo>();
        if (disparo != null)
        {
            campoRecargando = typeof(JugadorDisparo).GetField("recargando", BindingFlags.Instance | BindingFlags.NonPublic);
            disparo.AlCambiarMunicion.AddListener(ActualizarTextoMunicion);
            ActualizarTextoMunicion(disparo.MunicionCargador, disparo.MunicionReserva);
        }

        if (textoRecargando != null) textoRecargando.gameObject.SetActive(false);
    }

    void Update()
    {
        if (disparo == null) return;

        // Lee el estado real de recarga de JugadorDisparo
        bool estaRecargando = campoRecargando != null && (bool)campoRecargando.GetValue(disparo);

        if (textoRecargando != null)
            textoRecargando.gameObject.SetActive(estaRecargando);

        ActualizarTextoMunicion(disparo.MunicionCargador, disparo.MunicionReserva);
    }

    void ActualizarTextoMunicion(int cargador, int reserva)
    {
        if (textoMunicion == null) return;
        textoMunicion.text = $"BALAS: {cargador} / {reserva}";
        textoMunicion.color = cargador == 0 ? Color.red : Color.white;
    }
}
