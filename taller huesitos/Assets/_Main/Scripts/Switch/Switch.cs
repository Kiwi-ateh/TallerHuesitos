using UnityEngine;
using TMPro;

public class Switch : MonoBehaviour
{
    public int entero;
    public TMP_Text textoResultado;

    void Start()
    {
        entero = 0;
        EstadosDelJuego(entero);
    }

    void Update()
    {

    }

    public void EstadosDelJuego(int numero)
    {
        switch (numero)
        {
            case 0:
                Debug.Log("Opción 0: ¿Qué harás, viajero?");
                textoResultado.text = "¿Qué harás, viajero?";
                break;
            case 1:
                Debug.Log("Opción 1: Decidiste explorar el bosque.");
                textoResultado.text = "Decidiste explorar el bosque.";
                break;
            case 2:
                Debug.Log("Opción 2: Regresaste al pueblo.");
                textoResultado.text = "Regresaste al pueblo.";
                break;
            default:
                Debug.Log("Opción no válida.");
                break;
        }
    }
}