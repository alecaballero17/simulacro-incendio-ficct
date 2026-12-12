using TMPro;
using UnityEngine;

// Muestra u oculta el texto de ayuda en la parte inferior de la pantalla.
public class IndicacionHUD : MonoBehaviour
{
    [SerializeField] TMP_Text texto;
    [SerializeField] GameObject marco;

    void Start()
    {
        Ocultar();
    }

    public void Mostrar(string mensaje)
    {
        if (string.IsNullOrEmpty(mensaje)) { Ocultar(); return; }
        if (marco != null) marco.SetActive(true);
        texto.text = mensaje;
        texto.enabled = true;
    }

    public void Ocultar()
    {
        // Al salir de Play, Unity destruye los objetos en cualquier orden:
        // si el texto ya no existe, no hay nada que ocultar.
        if (texto != null)
        {
            texto.enabled = false;
        if (marco != null) marco.SetActive(false);
        }
    }
}
