using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    public void Jugar()
    {
        // 1. Le decimos a la pantalla de carga cuál escena queremos abrir después
        pantallacarga.escenaDestino = "Pieza1_zepe";

        // 2. Cargamos la escena de la pantalla de carga 
        // (REEMPLAZA "NombreDeTuEscenaDeCarga" por el nombre exacto de tu escena de carga en Unity)
        SceneManager.LoadScene("pantallacarga_majo");
    }

    public void Salir()
    {
        Debug.Log("Saliendo del juego...");
        Application.Quit();
    }
}