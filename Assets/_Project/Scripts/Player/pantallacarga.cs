using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class pantallacarga : MonoBehaviour
{
    [Header("Configuración de Carga del Juego")]
    [SerializeField] private Slider barraDeCarga;
    [SerializeField] private float tiempoMinimoCarga = 5.0f; // Tiempo en segundos que durará la pantalla

    // Variable estática que recibe la escena destino enviada desde el menú
    public static string escenaDestino = "Pieza1_zepe";

    private void Start()
    {
        StartCoroutine(CargarEscena());
    }

    private IEnumerator CargarEscena()
    {
        float tiempoTranscurrido = 0f;

        // Inicia la carga asíncrona usando la escena destino
        AsyncOperation operacion = SceneManager.LoadSceneAsync(escenaDestino);
        operacion.allowSceneActivation = false;

        // Bucle hasta que transcurra el tiempo mínimo Y la escena esté lista en segundo plano
        while (tiempoTranscurrido < tiempoMinimoCarga || operacion.progress < 0.9f)
        {
            tiempoTranscurrido += Time.deltaTime;

            // Calcula el progreso de la barra basado en el tiempo
            float progresoBarra = Mathf.Clamp01(tiempoTranscurrido / tiempoMinimoCarga);

            if (barraDeCarga != null)
            {
                barraDeCarga.value = progresoBarra;
            }

            yield return null;
        }

        // Asegura que la barra llegue al 100% antes de cambiar de escena
        if (barraDeCarga != null)
        {
            barraDeCarga.value = 1f;
        }

        yield return new WaitForSeconds(0.3f);

        // Permite la transición final a la escena del juego ("Pieza1_zepe")
        operacion.allowSceneActivation = true;
    }
}