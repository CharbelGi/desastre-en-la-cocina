using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    [Header("Pestaña de Selección de Niveles")]
    public GameObject levelSelectPanel;

    public void Jugar()
    {
        PlayerPrefs.DeleteKey("SelectedLevelIndex");
        pantallacarga.escenaDestino = "Pieza1_zepe";
        SceneManager.LoadScene("pantallacarga_majo");
    }

    public void OpenLevelSelect()
    {
        if (levelSelectPanel != null)
        {
            levelSelectPanel.SetActive(true);
        }
    }

    public void CloseLevelSelect()
    {
        if (levelSelectPanel != null)
        {
            levelSelectPanel.SetActive(false);
        }
    }

    // 0 = Nivel 1, 1 = Nivel 2, 2 = Nivel 3, 3 = Nivel 4, 4 = Nivel 5
    public void SelectAndPlayLevel(int levelIndex)
    {
        int clampedIndex = Mathf.Clamp(levelIndex, 0, 4);
        PlayerPrefs.SetInt("SelectedLevelIndex", clampedIndex);
        PlayerPrefs.Save();

        Time.timeScale = 1f;
        pantallacarga.escenaDestino = "Pieza1_zepe";
        SceneManager.LoadScene("pantallacarga_majo");
    }

    public void Salir()
    {
        Debug.Log("Saliendo del juego...");
        Application.Quit();
    }
}