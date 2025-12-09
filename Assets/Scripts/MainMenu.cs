using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    [Header("Paneller")]
    public GameObject panelMainMenu;
    public GameObject panelOptions;
    public GameObject panelCredits;

    public void StartGame()
    {
        // Ana menü panelini gizle
        panelMainMenu.SetActive(false);

        // Oyun sahnesine geç
        SceneManager.LoadScene("Level1"); // Sahne adýný burada kontrol et
    }

    public void OpenOptions()
    {
        panelMainMenu.SetActive(false);
        panelOptions.SetActive(true);
    }

    public void CloseOptions()
    {
        panelOptions.SetActive(false);
        panelMainMenu.SetActive(true);
    }

    public void ShowCredits()
    {
        panelMainMenu.SetActive(false);
        panelCredits.SetActive(true);
    }

    public void CloseCredits()
    {
        panelCredits.SetActive(false);
        panelMainMenu.SetActive(true);
    }

    public void QuitGame()
    {
        Debug.Log("Oyun kapatýlýyor...");
        Application.Quit();
    }
}
