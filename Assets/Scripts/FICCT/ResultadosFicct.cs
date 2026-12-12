using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class ResultadosFicct : MonoBehaviour
{
    public TMP_Text estado;
    public TMP_Text titulo;
    public TMP_Text motivo;
    public TMP_Text tiempo;
    public TMP_Text evacuadas;
    public TMP_Text rescates;
    public TMP_Text salud;
    public TMP_Text pulsador;
    public TMP_Text atencion;
    public TMP_Text detalle;
    public DegradadoFicct acento;
    public Image barraEvacuadas;
    public Image barraRescates;
    public Image barraSalud;

    public void Mostrar(SimulacroFicct simulacro, string razon, string kevin)
    {
        acento.Cambiar(
            simulacro.Exito ? new Color(.74f, .60f, 1f) : new Color(1f, .60f, .73f),
            new Color(1f, .79f, .63f));
        barraEvacuadas.fillAmount = (float)simulacro.Evacuadas / simulacro.personas.Length;
        barraRescates.fillAmount = simulacro.Rescatadas / 3f;
        barraSalud.fillAmount = simulacro.Vida / 100f;
        estado.text = simulacro.Exito ? "ÉXITO" : "FRACASO";
        titulo.text = simulacro.Exito ? "Evacuación completada" : "Evacuación incompleta";
        motivo.text = razon;
        var transcurrido = System.TimeSpan.FromSeconds(simulacro.Tiempo);
        tiempo.text = transcurrido.ToString(@"mm\:ss");
        evacuadas.text = $"{simulacro.Evacuadas}/{simulacro.personas.Length}";
        rescates.text = $"{simulacro.Rescatadas}/3";
        salud.text = $"{simulacro.Vida:0}%";
        pulsador.text = "Alarma activada";
        atencion.text = $"{simulacro.Atendidas}/3 personas recibieron un botiquín";
        detalle.text = $"Focos apagados  {simulacro.Apagados}     ·     Kevin  {kevin}";
        gameObject.SetActive(true);
    }
}
