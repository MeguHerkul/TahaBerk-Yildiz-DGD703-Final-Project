using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Utilities;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public GameObject pressAnyButtonText;
    public GameObject menuButtons;
    public GameObject settingsPanel;

    private void Start()
    {
        // Baslangicta sadece "PRESS ANY BUTTON" gorunsun
        pressAnyButtonText.SetActive(true);
        menuButtons.SetActive(false);

        // Herhangi bir tusa basilinca menuyu ac
        InputSystem.onAnyButtonPress.CallOnce(control => OpenMenu());
    }

    void OpenMenu()
    {
        pressAnyButtonText.SetActive(false);
        menuButtons.SetActive(true);
    }

    public void PlayGame()
    {
        SceneManager.LoadScene("SampleScene");
    }

    public void OpenSettings()
    {
        settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        settingsPanel.SetActive(false);
    }

    public void QuitGame()
    {
        Debug.Log("Quit");
        Application.Quit();
    }
}
