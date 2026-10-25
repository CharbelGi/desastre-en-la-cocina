using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class pantallacarga : MonoBehaviour
{
    [Header("Configuración de Carga")]
    [SerializeField] private Slider barraDeCarga;
    [SerializeField] private string nombreEscenaMenu = "menu_fernando";
    [SerializeField] private float tiempoMinimoCarga = 3.0f; // Tiempo en segundos que durará la pantalla

    private void Start()
    {
        StartCoroutine(CargarEscena());
    }

    private IEnumerator CargarEscena()
    {
        float tiempoTranscurrido = 0f;

        // Inicia la carga asíncrona de la escena del menú
        AsyncOperation operacion = SceneManager.LoadSceneAsync(nombreEscenaMenu);
        operacion.allowSceneActivation = false;

        // Bucle hasta que transcurra el tiempo mínimo Y la escena esté cargada en segundo plano
        while (tiempoTranscurrido < tiempoMinimoCarga || operacion.progress < 0.9f)
        {
            tiempoTranscurrido += Time.deltaTime;

            // Calcula el progreso simulado basado en el tiempo transcurrido
            float progresoBarra = Mathf.Clamp01(tiempoTranscurrido / tiempoMinimoCarga);

            if (barraDeCarga != null)
            {
                barraDeCarga.value = progresoBarra;
            }

            yield return null;
        }

        // Asegura que la barra se llene por completo antes de cambiar
        if (barraDeCarga != null)
        {
            barraDeCarga.value = 1f;
        }

        yield return new WaitForSeconds(0.3f);

        // Permite la transición a la escena del menú
        operacion.allowSceneActivation = true;
    }
}