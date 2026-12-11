using UnityEngine;

public sealed class InteraccionFicct : Interactuable
{
    public enum Accion { Alarma, Extintor, Rescate }

    public SimulacroFicct simulacro;
    public Accion accion;
    public PersonaFicct persona;

    public override string TextoIndicacion => accion switch
    {
        Accion.Alarma => "E  Activar alarma",
        Accion.Extintor => "E  Recoger extintor",
        _ => $"E  Guiar a {persona.nombreVisible}"
    };

    public override bool PuedeInteractuar => accion switch
    {
        Accion.Alarma => !simulacro.Emergencia,
        Accion.Extintor => !simulacro.Equipado,
        _ => simulacro.Emergencia && !persona.Guiada && !persona.EnPatio
    };

    public override string MotivoBloqueo => accion == Accion.Rescate
        ? (persona.Guiada ? $"{persona.nombreVisible} te está siguiendo" : "Activa primero la alarma")
        : "Alarma activada";

    public override void Interactuar()
    {
        if (!PuedeInteractuar) return;
        switch (accion)
        {
            case Accion.Alarma:
                simulacro.IniciarEmergencia();
                break;
            case Accion.Extintor:
                simulacro.RecogerExtintor();
                gameObject.SetActive(false);
                break;
            case Accion.Rescate:
                persona.Guiar();
                break;
        }
    }
}

